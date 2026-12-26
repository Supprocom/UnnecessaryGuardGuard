using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        /// <summary>
        /// True when what flows into <paramref name="value"/> comes through a chain of helpers longer than
        /// <c>ugg_limit_cross_method_depth</c>, so that a proof about it stopped before the end of the chain: the calls in the
        /// value and in the writes, under <paramref name="root"/>, of what it reads, and in each helper the same for what it
        /// returns or writes back. A recursive helper is such a chain.
        /// </summary>
        public bool HelperChainPassesDepth(IOperation value, IOperation root)
        {
            var seen = new HashSet<(ISymbol Helper, int Depth)>();
            var pending = new Stack<(IEnumerable<IOperation> Values, IOperation Root, int Depth)>();
            pending.Push((new[] { value }, root, 0));
            while (pending.Count > 0)
            {
                var (values, within, depth) = pending.Pop();
                foreach (var call in CallsInto(values, within))
                {
                    var helper = call.TargetMethod.OriginalDefinition;
                    if (!IsFollowedHelper(helper) || _bodies.BodyOf(helper) is not { } next)
                    {
                        continue;
                    }

                    if (depth >= _limits.CrossMethodDepth)
                    {
                        return true;
                    }

                    if (seen.Add((helper, depth + 1)))
                    {
                        var handedOut = GetReturnInfo(next.Root).ValueOperations
                            .Concat(helper.Parameters.Where(IsWrittenBack).SelectMany(parameter => SourcesOf(parameter, next.Root)));
                        pending.Push((handedOut.ToList(), next.Root, depth + 1));
                    }
                }
            }

            return false;
        }

        // Whether the helper is as deep as the setting allows, so that it isn't read; where it could have been, that is recorded.
        private bool DepthReached(IMethodSymbol definition)
        {
            NoteHelperMargin(_limits.CrossMethodDepth);
            if (_helperEvalDepth < _limits.CrossMethodDepth)
            {
                return false;
            }

            Analysis.DialHits.Note(Analysis.DialKind.CrossMethodDepth, definition.DeclarationsIn(_compilation).FirstOrDefault()?.GetSyntax());
            return true;
        }

        // The calls in the values, and in every write of what they read, transitively.
        private static IEnumerable<IInvocationOperation> CallsInto(IEnumerable<IOperation> values, IOperation root)
        {
            var read = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<IOperation>(values);
            var visited = new HashSet<IOperation>();
            while (pending.Count > 0)
            {
                foreach (var node in pending.Pop().DescendantsAndSelf())
                {
                    if (!visited.Add(node))
                    {
                        continue;
                    }

                    if (node is IInvocationOperation call)
                    {
                        yield return call;
                    }

                    if (ReadOrWritten(node) is { } symbol && read.Add(symbol))
                    {
                        foreach (var source in SourcesOf(symbol, root))
                        {
                            pending.Push(source);
                        }
                    }
                }
            }
        }

        private static ISymbol? ReadOrWritten(IOperation node) =>
            node switch
            {
                ILocalReferenceOperation local => local.Local,
                IParameterReferenceOperation parameter => parameter.Parameter,
                IFieldReferenceOperation field => field.Field,
                IPropertyReferenceOperation property => property.Property,
                _ => null,
            };

        // What a value of the symbol can come from: what is assigned or matched into it, and a call that takes it by reference.
        private static IEnumerable<IOperation> SourcesOf(ISymbol symbol, IOperation root)
        {
            bool Names(IOperation target) =>
                target.DescendantsAndSelf().Any(node => SymbolEqualityComparer.Default.Equals(ReadOrWritten(node), symbol));

            foreach (var node in root.DescendantsAndSelf())
            {
                var source = node switch
                {
                    IVariableDeclaratorOperation declarator when SymbolEqualityComparer.Default.Equals(declarator.Symbol, symbol) =>
                        declarator.GetVariableInitializer()?.Value,
                    IAssignmentOperation write when Names(write.Target) => write.Value,
                    IForEachLoopOperation loop when loop.Locals.Contains(symbol, SymbolEqualityComparer.Default) => loop.Collection,
                    IDeclarationPatternOperation pattern when SymbolEqualityComparer.Default.Equals(pattern.DeclaredSymbol, symbol) => Matched(pattern),
                    IRecursivePatternOperation pattern when SymbolEqualityComparer.Default.Equals(pattern.DeclaredSymbol, symbol) => Matched(pattern),
                    IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument when Names(argument.Value) => argument.Parent,
                    _ => null,
                };
                if (source is not null)
                {
                    yield return source;
                }
            }
        }

        private static IOperation? Matched(IOperation pattern)
        {
            for (var current = pattern.Parent; current is not null; current = current.Parent)
            {
                switch (current)
                {
                    case IIsPatternOperation test:
                        return test.Value;
                    case ISwitchExpressionOperation choice:
                        return choice.Value;
                    case ISwitchOperation choice:
                        return choice.Value;
                    default:
                        break;
                }
            }

            return null;
        }

        private static bool IsWrittenBack(IParameterSymbol parameter) => parameter.RefKind is RefKind.Ref or RefKind.Out;

        // A call that can't run another body, and that hands out a value: what it returns, or what it writes back.
        private static bool IsFollowedHelper(IMethodSymbol definition) =>
            !(definition.IsAbstract || definition.IsVirtual || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType is not { } owner || owner.TypeKind == TypeKind.Interface)
            && definition.MethodKind is MethodKind.Ordinary
            && !definition.IsAsync && !definition.IsExtern && definition.RefKind == RefKind.None
            && (!definition.ReturnsVoid || definition.Parameters.Any(IsWrittenBack));
    }
}
