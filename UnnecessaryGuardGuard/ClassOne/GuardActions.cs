using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.Engine;
using UnnecessaryGuardGuard.Guards;

namespace UnnecessaryGuardGuard.ClassOne
{
    /// <summary>
    /// Compares whole diverting branches (spec section 3): every pre-jump assignment in order, the jump/return target, and
    /// for refuses the exact exception constructor/helper, <c>paramName</c> (including <c>[CallerArgumentExpression]</c>), and
    /// message/value arguments. A branch with calls, local declarations, loops, nested branches, or dynamic throws has no key.
    /// </summary>
    internal static class GuardActions
    {
        private const string CallerArgumentAttributeName = "System.Runtime.CompilerServices.CallerArgumentExpressionAttribute";

        /// <summary>A text that is equal for two guards with the same whole-branch action, or null when the action can't be compared.</summary>
        public static string? KeyOf(GuardSite site, Compilation compilation) => Of(site, compilation)?.Key;

        // The action of a guard does not change, and the walk past later guards asks for it once for every earlier guard.
        private static readonly ConditionalWeakTable<GuardSite, StrongBox<GuardAction?>> BySite = new();

        /// <summary>The full action summary of a guard, or null when the action cannot be compared soundly.</summary>
        public static GuardAction? Of(GuardSite site, Compilation compilation) =>
            BySite.GetValue(site, key => new StrongBox<GuardAction?>(Summarize(key, compilation))).Value;

        private static GuardAction? Summarize(GuardSite site, Compilation compilation)
        {
            var reads = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            var fallThroughTargets = new HashSet<ISymbol>(SymbolEqualityComparer.Default);
            string? key = site.Operation switch
            {
                IInvocationOperation invocation when site.Kind == GuardKind.Refuse => KeyOfThrowHelperInvocation(invocation, reads, compilation),
                IConditionalOperation conditional when site.Node is IfStatementSyntax => KeyOfIf(site, conditional, reads, fallThroughTargets, compilation),
                _ => null,
            };
            return key is null
                ? null
                : new GuardAction(key, reads.ToImmutableArray(), fallThroughTargets.ToImmutableArray());
        }

        /// <summary>True for an <c>if</c> guard whose continuing branch holds no statement, so nothing runs between its condition and what follows.</summary>
        public static bool ContinuesImmediately(GuardSite site)
        {
            if (site.Operation is not IConditionalOperation conditional)
            {
                return site.Operation is IInvocationOperation;
            }

            IOperation? continuing = site.FiresWhenConditionFalse ? conditional.WhenTrue : conditional.WhenFalse;
            return continuing is null || (continuing is IBlockOperation { Operations.IsEmpty: true });
        }

        internal static string? ResolveCallerArgumentParamName(IInvocationOperation invocation, IArgumentOperation paramNameArg)
        {
            if (paramNameArg.ArgumentKind != ArgumentKind.DefaultValue)
            {
                return paramNameArg.Value.ConstantValue is { HasValue: true, Value: string explicitName } ? explicitName : null;
            }

            if (paramNameArg.Parameter is not { } parameter)
            {
                return null;
            }

            foreach (AttributeData attribute in parameter.GetAttributes())
            {
                if (WellKnown.IsLibraryType(attribute.AttributeClass, CallerArgumentAttributeName)
                    && !attribute.ConstructorArguments.IsEmpty
                    && ConstantReads.StringOf(attribute.ConstructorArguments[0]) is { } targetParamName)
                {
                    IArgumentOperation? targetArg = invocation.Arguments.FirstOrDefault(a =>
                        string.Equals(a.Parameter?.Name, targetParamName, StringComparison.Ordinal));
                    return targetArg is null ? null : ProofText.Normalize(targetArg.Value.Syntax);
                }
            }

            return paramNameArg.Value.ConstantValue is { HasValue: true, Value: string defaultString } ? defaultString : null;
        }

        private static string? KeyOfThrowHelperInvocation(IInvocationOperation invocation, HashSet<ISymbol> reads, Compilation compilation)
        {
            IMethodSymbol method = invocation.TargetMethod;
            // ArgumentException's static members (ThrowIfNullOrEmpty, ThrowIfNullOrWhiteSpace) are not keyed here.
            if (!method.IsStatic
                || WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentException")
                || !WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentNullException", "System.ArgumentOutOfRangeException", "System.ObjectDisposedException"))
            {
                return null;
            }

            if (string.Equals(method.Name, "ThrowIfNull", StringComparison.Ordinal)
                && WellKnown.IsLibraryType(method.ContainingType, "System.ArgumentNullException")
                && invocation.Arguments.Length == method.Parameters.Length
                && invocation.Arguments.FirstOrDefault(a => string.Equals(a.Parameter?.Name, "paramName", StringComparison.Ordinal)) is { } nullParamArg
                && ResolveCallerArgumentParamName(invocation, nullParamArg) is { } nullParamName)
            {
                return "refuse:System.ArgumentNullException(paramName)|s:" + nullParamName;
            }

            var builder = new StringBuilder("refuse:helper:");
            builder.Append(method.OriginalDefinition.ToDisplayString());
            foreach (IArgumentOperation argument in ArgumentOrder.ByParameter(invocation.Arguments))
            {
                string param = argument.Parameter?.Name ?? string.Empty;
                builder.Append('|').Append(param).Append('=');
                if (string.Equals(param, "paramName", StringComparison.Ordinal))
                {
                    if (ResolveCallerArgumentParamName(invocation, argument) is not { } resolved)
                    {
                        return null;
                    }

                    builder.Append("s:").Append(resolved);
                    continue;
                }

                // Skip the primary tested value argument (the condition itself covers what fires), but keep comparison/instance arguments (e.g. `other`).
                if (argument.Parameter?.Ordinal == 0)
                {
                    builder.Append('_');
                    continue;
                }

                if (!AppendActionExpression(builder, argument.Value, reads, compilation))
                {
                    return null;
                }
            }

            return builder.ToString();
        }

        private static IOperation? FiringBranchOf(GuardSite site, IConditionalOperation conditional) =>
            site.FiresWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;

        private static string? KeyOfIf(
            GuardSite site,
            IConditionalOperation conditional,
            HashSet<ISymbol> reads,
            HashSet<ISymbol> fallThroughTargets, Compilation compilation)
        {
            if (FiringBranchOf(site, conditional) is not { } branch)
            {
                return null;
            }

            ImmutableArray<IOperation> statements = branch is IBlockOperation block ? block.Operations : ImmutableArray.Create(branch);
            if (statements.IsEmpty)
            {
                return null;
            }

            IOperation lastRaw = statements[statements.Length - 1];
            IOperation last = lastRaw is IExpressionStatementOperation exprStmt ? exprStmt.Operation : lastRaw;
            bool endsWithJumpOrThrow = last is IThrowOperation or IReturnOperation or IBranchOperation
                || (site.Kind == GuardKind.Refuse && last is IInvocationOperation);

            if (!endsWithJumpOrThrow)
            {
                return site.Kind == GuardKind.Replace ? KeyOfFallThroughWrites(statements, reads, fallThroughTargets, compilation) : null;
            }

            var prefixBuilder = new StringBuilder();
            for (int i = 0; i < statements.Length - 1; i++)
            {
                if (WriteKey(statements[i], reads, out _, compilation) is not { } writeKey)
                {
                    return null;
                }

                prefixBuilder.Append("pre:").Append(writeKey).Append(';');
            }

            string? jumpKey = last switch
            {
                IThrowOperation thrown => KeyOfThrowOperation(thrown, reads, compilation),
                IInvocationOperation helperCall when site.Kind == GuardKind.Refuse => KeyOfThrowHelperInvocation(helperCall, reads, compilation),
                IReturnOperation { Kind: OperationKind.Return } returned => KeyOfReturn(returned, reads, compilation),
                IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue } branched =>
                    "branch:" + branched.BranchKind + ":" + (branched.Target?.Name ?? string.Empty),
                _ => null,
            };
            return jumpKey is null ? null : prefixBuilder.Append(jumpKey).ToString();
        }

        private static string? KeyOfThrowOperation(IThrowOperation thrown, HashSet<ISymbol> reads, Compilation compilation)
        {
            if (thrown.Exception is null
                || ValidityTests.StripConversions(thrown.Exception) is not IObjectCreationOperation { Constructor: { } ctor } creation
                || (creation.Initializer is not null && !creation.Initializer.Initializers.IsEmpty))
            {
                return null;
            }

            if (ctor.Parameters is [{ Name: "paramName" }]
                && WellKnown.IsLibraryType(ctor.ContainingType, "System.ArgumentNullException")
                && creation.Arguments.Length == 1
                && creation.Arguments[0].Value.ConstantValue is { HasValue: true, Value: string nullParamName })
            {
                return "refuse:System.ArgumentNullException(paramName)|s:" + nullParamName;
            }

            var builder = new StringBuilder("refuse:ctor:");
            builder.Append(ctor.OriginalDefinition.ToDisplayString());
            foreach (IArgumentOperation argument in ArgumentOrder.ByParameter(creation.Arguments))
            {
                builder.Append('|').Append(argument.Parameter?.Name).Append('=');
                if (!AppendActionExpression(builder, argument.Value, reads, compilation))
                {
                    return null;
                }
            }

            return builder.ToString();
        }

        private static string? KeyOfReturn(IReturnOperation returned, HashSet<ISymbol> reads, Compilation compilation)
        {
            IOperation? value = ValidityTests.StripConversions(returned.ReturnedValue);
            if (value is null)
            {
                return "return:void";
            }

            var builder = new StringBuilder("return:");
            if (!AppendActionExpression(builder, value, reads, compilation))
            {
                return null;
            }

            builder.Append(':').Append(returned.ReturnedValue?.Type?.ToDisplayString());
            return builder.ToString();
        }

        private static string? KeyOfFallThroughWrites(
            ImmutableArray<IOperation> statements,
            HashSet<ISymbol> reads,
            HashSet<ISymbol> fallThroughTargets, Compilation compilation)
        {
            var keys = new List<string>(statements.Length);
            foreach (IOperation statement in statements)
            {
                if (WriteKey(statement, reads, out ISymbol? target, compilation) is not { } key || target is null)
                {
                    return null;
                }

                fallThroughTargets.Add(target);
                keys.Add(key);
            }

            return "writes:" + string.Join(";", keys);
        }

        private static string? WriteKey(IOperation statement, HashSet<ISymbol> reads, out ISymbol? targetSymbol, Compilation compilation)
        {
            targetSymbol = null;
            if (statement is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { IsRef: false } assignment })
            {
                return null;
            }

            ISymbol? written = StatementSafety.SymbolOf(ValidityTests.StripConversions(assignment.Target));
            if (written is null)
            {
                return null;
            }

            if (assignment.Target is IFieldReferenceOperation { Instance: { } fieldInstance }
                && fieldInstance is not IInstanceReferenceOperation { ReferenceKind: InstanceReferenceKind.ContainingTypeInstance })
            {
                return null;
            }

            var builder = new StringBuilder();
            builder.Append(ProofText.Normalize(assignment.Target.Syntax)).Append('=');
            if (!AppendActionExpression(builder, assignment.Value, reads, compilation))
            {
                return null;
            }

            targetSymbol = written;
            return builder.ToString();
        }

        /// <summary>The text a compile-time constant has in an action's key. The compiler gives its value as an untyped object, and this is where it is read.</summary>
        [GuardBoundary]
        private static string ConstantKey(IOperation constant) =>
            constant.ConstantValue.Value switch
            {
                string str => "s:" + str.Length.ToString(CultureInfo.InvariantCulture) + ":" + str,
                null => "null",
                var other => "c:" + constant.Type?.ToDisplayString() + ":" + Convert.ToString(other, CultureInfo.InvariantCulture),
            };

        private static bool AppendActionExpression(StringBuilder builder, IOperation? expression, HashSet<ISymbol> reads, Compilation compilation)
        {
            IOperation? stripped = ValidityTests.StripConversions(expression);
            if (stripped is null)
            {
                return false;
            }

            if (stripped is IDefaultValueOperation)
            {
                builder.Append("default:").Append(stripped.Type?.ToDisplayString());
                return true;
            }

            if (stripped.ConstantValue.HasValue)
            {
                builder.Append(ConstantKey(stripped));
                return true;
            }

            if (!IsPureActionExpression(stripped, reads, compilation))
            {
                return false;
            }

            builder.Append("e:").Append(ProofText.Normalize(stripped.Syntax));
            return true;
        }

        private static bool IsPureActionExpression(IOperation root, HashSet<ISymbol> reads, Compilation compilation)
        {
            foreach (IOperation node in root.DescendantsAndSelf())
            {
                switch (node)
                {
                    case ILocalReferenceOperation local:
                        reads.Add(local.Local);
                        break;
                    case IParameterReferenceOperation parameter:
                        reads.Add(parameter.Parameter);
                        break;
                    case IFieldReferenceOperation field:
                        if (field.Field.IsVolatile)
                        {
                            return false;
                        }

                        reads.Add(field.Field);
                        break;
                    case IPropertyReferenceOperation property:
                        if (!FactCalls.IsLibraryProperty(property.Property, compilation) && !FactCalls.IsPlainAutoProperty(property.Property, compilation))
                        {
                            return false;
                        }

                        reads.Add(property.Property);
                        break;
                    case IInvocationOperation invocation:
                        if (!FactCalls.IsOperationTable(invocation.TargetMethod))
                        {
                            return false;
                        }

                        break;
                    case IAssignmentOperation or IIncrementOrDecrementOperation or IAwaitOperation or IObjectCreationOperation
                        or IArrayCreationOperation or IAnonymousFunctionOperation or IDynamicInvocationOperation
                        or IDynamicObjectCreationOperation or IDynamicMemberReferenceOperation or IDynamicIndexerAccessOperation:
                        return false;
                    case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out }:
                        return false;
                    default:
                        break;
                }
            }

            return true;
        }
    }
}
