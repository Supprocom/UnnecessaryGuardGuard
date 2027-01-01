using System;
using System.Collections.Immutable;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;
using Microsoft.CodeAnalysis.Text;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Facts.CrossMethod;
using UnnecessaryGuardGuard.Facts.Engine;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>Walks one member body and collects its guards and drops (spec 2.2 and 2.3).</summary>
    internal sealed class GuardWalker
    {
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<IMethodSymbol>>> PairwiseInequalityMethodsCache = new();
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<Compilation, Lazy<System.Collections.Generic.HashSet<ISymbol>>> WrittenOriginalSymbolsCache = new();

        private readonly ISymbolFacts? _symbolFacts;
        private readonly SemanticModel _model;
        private readonly ISymbol _containing;
        private readonly bool _insideBoundary;
        private readonly ITypeSymbol? _returnType;
        private readonly ITypeSymbol? _effectiveReturnType;
        private readonly ImmutableArray<GuardSite>.Builder _guards = ImmutableArray.CreateBuilder<GuardSite>();
        private readonly ImmutableArray<DropSite>.Builder _drops = ImmutableArray.CreateBuilder<DropSite>();
        private readonly ImmutableArray<ListedSite>.Builder _listed = ImmutableArray.CreateBuilder<ListedSite>();
        private readonly ImmutableArray<GuardSite>.Builder _narrowingOnly = ImmutableArray.CreateBuilder<GuardSite>();
        private readonly System.Collections.Generic.Dictionary<IConditionalOperation, IOperation> _bareSkips = new System.Collections.Generic.Dictionary<IConditionalOperation, IOperation>();
        private readonly System.Collections.Generic.HashSet<ILocalSymbol> _following = new(SymbolEqualityComparer.Default);
        private ImmutableArray<LoopContext> _loops = ImmutableArray<LoopContext>.Empty;
        private IOperation? _body;
        private bool _capReached;
        private int _exitStart = -1;
        private System.Collections.Generic.Dictionary<ILocalSymbol, System.Collections.Generic.List<(IOperation Operation, IOperation Value)>>? _writes;
        private ILocalSymbol? _resultLocal;

        private readonly bool _isPackable;

        public GuardWalker(SemanticModel model, ISymbol containing, bool insideBoundary, bool isPackable, ISymbolFacts? symbolFacts = null)
        {
            _isPackable = isPackable;
            _symbolFacts = symbolFacts;
            _model = model;
            _containing = containing;
            _insideBoundary = insideBoundary;
            _returnType = (containing as IMethodSymbol)?.ReturnType;
            _effectiveReturnType = EffectiveReturnType(model.Compilation, _returnType);
        }

        internal static ITypeSymbol? EffectiveReturnType(Compilation compilation, ITypeSymbol? type)
        {
            if (type is INamedTypeSymbol { IsGenericType: true, TypeArguments.IsEmpty: false } named
                && (WellKnown.IsSdkType(compilation, named, "System.Threading.Tasks.Task`1") || WellKnown.IsSdkType(compilation, named, "System.Threading.Tasks.ValueTask`1")))
            {
                return named.TypeArguments[0];
            }

            return type;
        }

        internal static bool IsNullableReturnType(ITypeSymbol? type) => IsNullableType(type);

        public ImmutableArray<GuardSite> Guards => _guards.ToImmutable();

        public ImmutableArray<DropSite> Drops => _drops.ToImmutable();

        /// <summary>The sites that are listed but are no guard: assertions, and arms that read the switched value.</summary>
        public ImmutableArray<ListedSite> Listed => _listed.ToImmutable();

        /// <summary>The exception type a throw operation throws, when known (a rethrow has none).</summary>
        public static ITypeSymbol? ThrownType(IThrowOperation thrown) => ValidityTests.StripConversions(thrown.Exception)?.Type;

        /// <summary>The sites that are narrowings only (spec 2.2): never candidates of Class 1 or Class 2.</summary>
        public ImmutableArray<GuardSite> NarrowingOnly => _narrowingOnly.ToImmutable();

        public void Walk(IOperation body)
        {
            _body = body;
            _resultLocal = TerminalResultLocal();
            Visit(body, ImmutableArray<LoopContext>.Empty);
            AddReplacedValues(body);
            AddSiblingAnswers(body);
        }

        // The local the method hands back on its terminal return (a single local reference), or null if the method does not end
        // with `return <one local>;`. Used to recognise an early `return kept;` that only means "stop here" because it returns the
        // same variable the method returns at the end (spec 2.3): such an early return is a silent skip, like `return;` in a void method.
        private IBlockOperation? BodyBlock() =>
            _body switch
            {
                IMethodBodyOperation m => m.BlockBody ?? m.ExpressionBody,
                IConstructorBodyOperation c => c.BlockBody ?? c.ExpressionBody,
                ILocalFunctionOperation l => l.Body,
                IBlockOperation b => b,
                _ => null,
            };

        private ILocalSymbol? TerminalReturnLocalUnchecked()
        {
            var block = BodyBlock();
            return block is { Operations.IsEmpty: false } && block.Operations[^1] is IReturnOperation { ReturnedValue: ILocalReferenceOperation reference }
                ? reference.Local
                : null;
        }

        private ILocalSymbol? TerminalResultLocal()
        {
            var block = BodyBlock();
            if (block is null)
            {
                return null;
            }

            // block.Operations excludes the closing brace, so the last operation is the method's terminal statement.
            var terminal = block.Operations.IsEmpty ? null : block.Operations.Last();
            return terminal is IReturnOperation { ReturnedValue: ILocalReferenceOperation reference } && !IsGivenAnotherValue(block, reference.Local) ? reference.Local : null;
        }

        // Whether the local gets a value anywhere but where it is declared: it is declared without one, assigned, stepped, or passed by ref or out.
        private static bool IsGivenAnotherValue(IOperation body, ILocalSymbol local)
        {
            bool Is(IOperation target) => target is ITupleOperation tuple
                ? tuple.Elements.Any(Is)
                : ValidityTests.StripConversions(target) is ILocalReferenceOperation read && SymbolEqualityComparer.Default.Equals(read.Local, local);
            return body.DescendantsAndSelf().Any(operation => operation switch
            {
                IAssignmentOperation assignment => Is(assignment.Target),
                IIncrementOrDecrementOperation step => Is(step.Target),
                IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out, Value: not IDeclarationExpressionOperation } argument => Is(argument.Value),
                IVariableDeclaratorOperation { Initializer: null, Parent: IVariableDeclarationOperation { Initializer: null } } declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, local),
                _ => false,
            });
        }

        // The local a branch hands back on its terminal `return <local>;`, compared as a symbol against the method's own terminal local (spec 2.3).
        // A return of that same local only means "stop here" and is a silent skip, like `return;` in a void method; anything else yields null.
        private ILocalSymbol? LocalOfTerminalReturn(IOperation? branch) =>
            branch switch
            {
                IReturnOperation { ReturnedValue: ILocalReferenceOperation reference } =>
                    SymbolEqualityComparer.Default.Equals(reference.Local, _resultLocal) ? _resultLocal : null,
                IBlockOperation block => block.Operations.IsEmpty ? null : LocalOfTerminalReturn(block.Operations[block.Operations.Length - 1]),
                _ => null,
            };

        // A constant that takes the place of a value (ReplacedValues). Where another rule already reports a replace, a reject or a clamp of the
        // same statement or expression, that report stands; what is only a skip, or not reported, gives way.
        private void AddReplacedValues(IOperation body)
        {
            foreach (var found in ReplacedValues.Find(_model.Compilation, body, IsRecording))
            {
                if (RuledAnswers.AnswersNotMine(_model.Compilation, _containing, found.Choice, found.Constant))
                {
                    continue;
                }

                bool Same(GuardSite site) => site.Node == found.Node;
                if (_guards.Concat(_narrowingOnly).Any(site => Same(site) && site.Columns.Reported && site.Kind is GuardKind.Replace or GuardKind.Reject or GuardKind.Clamp))
                {
                    continue;
                }

                foreach (var list in new[] { _guards, _narrowingOnly })
                {
                    for (var index = list.Count - 1; index >= 0; index--)
                    {
                        if (Same(list[index]))
                        {
                            list.RemoveAt(index);
                        }
                    }
                }

                var columns = new SiteColumns("known", "none", SiteColumnRules.ValueOf(GuardKind.Replace, found.Constant), Phrase: SiteColumnRules.ReplacementPhrase(found.Constant));
                _narrowingOnly.Add(new GuardSite(
                    found.Node, found.Choice, found.Constant.Syntax.GetLocation(), found.Condition.Syntax.ToString(), GuardKind.Replace, Flatten(found.Condition),
                    found.ConstantWhenFalse, exceptionType: null, _containing, _insideBoundary, exempt: false,
                    columns with { Rule = TraceRule.TracelessPrefix + "replaced-value", Reported = true }));
            }
        }

        // One method, one verdict: where every answer is a constant and one early return of a constant may be the method's own answer,
        // so may each other early return of a constant that passes over nothing with an effect.
        private void AddSiblingAnswers(IOperation body)
        {
            if (_containing is not IMethodSymbol method
                || method.ReturnType.SpecialType == SpecialType.System_Boolean
                || !_guards.Concat(_narrowingOnly).Any(IsMaybeOwnConstantAnswer)
                || !body.DescendantsAndSelf().OfType<IReturnOperation>().All(exit => exit.ReturnedValue is { } value && IsConstantAnswer(value)))
            {
                return;
            }

            var siblings = body.DescendantsAndSelf().OfType<IConditionalOperation>()
                .Where(test => ReturnsAConstantEarly(test) && !_guards.Concat(_narrowingOnly).Any(site => site.Node == test.Syntax))
                .ToList();
            foreach (var test in siblings)
            {
                var region = RegionOf(test);
                if (test.Syntax is not IfStatementSyntax statement
                    || region.Count == 0
                    || !region.All(other => YesNoAnswer.HasNoEffect(_model.Compilation, other)))
                {
                    continue;
                }

                var columns = TraceRule.Apply(ColumnsOfIf(test, GuardKind.Replace, firesWhenConditionFalse: false, statementAfter: null), GuardKind.Replace, SiteShape.Condition, testsInput: true);
                var span = TextSpan.FromBounds(statement.IfKeyword.SpanStart, statement.CloseParenToken.Span.End);
                _narrowingOnly.Add(new GuardSite(
                    statement, test, Location.Create(statement.SyntaxTree, span), statement.Condition.ToString(), GuardKind.Replace, Flatten(test.Condition),
                    firesWhenConditionFalse: false, exceptionType: null, _containing, _insideBoundary, exempt: false,
                    columns with { UnprovenMaybe = columns.Reported }));
            }
        }

        private static bool IsMaybeOwnConstantAnswer(GuardSite site) =>
            site is { Kind: GuardKind.Replace, Columns: { Reported: true, UnprovenMaybe: true }, Operation: IConditionalOperation test }
            && ReturnsAConstantEarly(test);

        // `if (c) return K;` standing directly in the method's body.
        private static bool ReturnsAConstantEarly(IConditionalOperation test) =>
            test is { Syntax: IfStatementSyntax, WhenFalse: null, Parent: IBlockOperation { Parent: null or IMethodBodyBaseOperation } }
            && (test.WhenTrue is IBlockOperation block ? BlockShapes.LoneStatementOf(block) : test.WhenTrue) is IReturnOperation { ReturnedValue: { } value }
            && ValidityTests.StripConversions(value) is { ConstantValue.HasValue: true };

        private static bool IsConstantAnswer(IOperation value) =>
            ValidityTests.StripConversions(value) switch
            {
                { ConstantValue.HasValue: true } => true,
                IThrowOperation => true,
                ISwitchExpressionOperation choice => choice.Arms.All(arm => IsConstantAnswer(arm.Value)),
                IConditionalOperation { WhenTrue: var first, WhenFalse: { } second } => IsConstantAnswer(first) && IsConstantAnswer(second),
                _ => false,
            };

        internal static bool IsDoesNotReturn(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation && IsDoesNotReturn(compilation, call);

        internal static bool IsDoesNotReturn(Compilation compilation, IInvocationOperation call) =>
            WellKnown.HasSdkAttribute(compilation, call.TargetMethod, "System.Diagnostics.CodeAnalysis.DoesNotReturnAttribute");

        private static bool HasDoesNotReturnIf(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation
            && call.TargetMethod.Parameters.Any(parameter => WellKnown.HasSdkAttribute(compilation, parameter, "System.Diagnostics.CodeAnalysis.DoesNotReturnIfAttribute"));

        // The BCL's own throw helpers: the referenced type with that metadata name, and the member. A user helper is not here: what it does is read
        // from its body (ThrowHelperSummary).
        private static readonly (string Type, string[] Members)[] BclThrowHelpers =
        {
            ("System.ArgumentNullException", new[] { "ThrowIfNull" }),
            ("System.ArgumentException", new[] { "ThrowIfNullOrEmpty", "ThrowIfNullOrWhiteSpace" }),
            ("System.ObjectDisposedException", new[] { "ThrowIf" }),
            (
                "System.ArgumentOutOfRangeException",
                new[]
                {
                    "ThrowIfNegative", "ThrowIfNegativeOrZero", "ThrowIfZero", "ThrowIfGreaterThan", "ThrowIfGreaterThanOrEqual",
                    "ThrowIfLessThan", "ThrowIfLessThanOrEqual", "ThrowIfEqual", "ThrowIfNotEqual",
                }
            ),
        };

        /// <summary>True for a call of one of the BCL's static throw helpers (ArgumentNullException.ThrowIfNull and the like): that referenced type and member.</summary>
        public static bool IsThrowHelper(IInvocationOperation call) =>
            call.SemanticModel?.Compilation is { } compilation && IsThrowHelper(compilation, call);

        /// <summary>The same where the call comes from a control flow graph, which has no semantic model of its own.</summary>
        public static bool IsThrowHelper(Compilation compilation, IInvocationOperation call)
        {
            var method = call.TargetMethod;
            return method.IsStatic
                && BclThrowHelpers.Any(helper => Array.IndexOf(helper.Members, method.Name) >= 0 && WellKnown.IsSdkType(compilation, method.ContainingType, helper.Type));
        }

        // object.Equals (overridden, or the method itself), or the member that implements IEquatable<T>.Equals or IEqualityComparer<T>.Equals.
        private static bool IsEqualityMethod(Compilation compilation, IMethodSymbol method)
        {
            for (var current = method; current is not null; current = current.OverriddenMethod)
            {
                if (current.ContainingType?.SpecialType == SpecialType.System_Object && current.MethodKind == MethodKind.Ordinary && current.Parameters.Length == 1)
                {
                    return true;
                }
            }

            return WellKnown.ImplementsSdkInterface(compilation, method, "System.IEquatable`1", "System.Collections.Generic.IEqualityComparer`1");
        }

        private static bool IsDebugAssert(IInvocationOperation call) =>
            WellKnown.IsSdkType(call, call.TargetMethod.ContainingType, "System.Diagnostics.Debug");

        private static bool IsClamp(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (!method.IsStatic || method.ContainingType is not { } owner || !ClampCalls.IsClampOwner(invocation, owner))
            {
                return false;
            }

            if (ClampCalls.IsClamp(invocation))
            {
                return true;
            }

            return (string.Equals(method.Name, "Min", StringComparison.Ordinal) || string.Equals(method.Name, "Max", StringComparison.Ordinal))
                && (invocation.Arguments.Any(argument => argument.Value.ConstantValue.HasValue) || IsPropertyBoundMinOrMax(invocation));
        }

        private static bool IsPropertyBoundMinOrMax(IInvocationOperation invocation)
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the .NET signatures of `System.Math.Min(a, b)` and `Max(a, b)`, which take two arguments.
            if (invocation.Arguments is not [var firstArgument, var secondArgument])
            {
                return false;
            }

            var first = ValidityTests.StripConversions(firstArgument.Value);
            var second = ValidityTests.StripConversions(secondArgument.Value);
            bool firstProp = IsUserDefinedSettingProperty(first);
            bool secondProp = IsUserDefinedSettingProperty(second);
            if (firstProp == secondProp)
            {
                return false;
            }

            var other = firstProp ? second : first;
            return other is not null
                && !other.ConstantValue.HasValue
                && !IsAccumulatorAssignment(invocation, other)
                && (other.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any()
                    || other.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any());
        }

        private static bool IsUserDefinedSettingProperty(IOperation? operation) =>
            operation is IPropertyReferenceOperation { Property: { IsStatic: false, IsIndexer: false } prop } property
            && !IsSizeRead(property)
            && prop.ContainingType is { } containing
            && property.SemanticModel?.Compilation is { } compilation
            && UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(containing, compilation);

        // The read of the size of an array, a string or a span (Length, LongLength), or the Count that implements ICollection's (IdentityUse resolves each by symbol).
        private static bool IsSizeRead(IPropertyReferenceOperation property) =>
            property.SemanticModel?.Compilation is { } compilation
            && Limits.IdentityUse.PropertyFact(property.Property, property.Instance?.Type, compilation) is not null;

        private static bool IsAccumulatorAssignment(IInvocationOperation invocation, IOperation variableOperand) =>
            invocation.Parent is ISimpleAssignmentOperation assignment
            && SymbolOf(ValidityTests.StripConversions(assignment.Target)) is { } targetSym
            && SymbolOf(variableOperand) is { } varSym
            && SymbolEqualityComparer.Default.Equals(targetSym, varSym);

        private static bool IsNullableType(ITypeSymbol? type) =>
            type is not null
            && (type.NullableAnnotation == NullableAnnotation.Annotated || type.OriginalDefinition.SpecialType == SpecialType.System_Nullable_T);

        private static ImmutableArray<IOperation> Flatten(IOperation? condition)
        {
            var parts = ImmutableArray.CreateBuilder<IOperation>();
            AddParts(condition, parts);
            return parts.ToImmutable();
        }

        private static void AddParts(IOperation? condition, ImmutableArray<IOperation>.Builder parts)
        {
            var pending = new System.Collections.Generic.Stack<IOperation?>();
            pending.Push(condition);
            while (pending.Count > 0)
            {
                var stripped = ValidityTests.StripConversions(pending.Pop());
                if (stripped is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } or)
                {
                    pending.Push(or.RightOperand);
                    pending.Push(or.LeftOperand);
                }
                else if (stripped is not null)
                {
                    parts.Add(stripped);
                }
            }
        }

        private static bool IsWrite(IOperation statement)
        {
            if (statement is not IExpressionStatementOperation expression)
            {
                return false;
            }

            switch (expression.Operation)
            {
                case IAssignmentOperation:
                case IIncrementOrDecrementOperation:
                    return true;
                case IInvocationOperation invocation:
                    return invocation.Arguments.Any(argument => argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out });
                default:
                    return false;
            }
        }

        private static bool HoldsOnlyWrites(IOperation branch)
        {
            var statements = branch is IBlockOperation block ? block.Operations : ImmutableArray.Create(branch);
            return statements.Length > 0 && statements.All(IsWrite);
        }

        // The first return of the body in source order; a return of a lambda or of a local function is not one of the body's.
        private static IReturnOperation? FindReturn(IOperation operation)
        {
            var pending = new System.Collections.Generic.Stack<IOperation>();
            pending.Push(operation);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    continue;
                }

                if (current is IReturnOperation { Kind: OperationKind.Return } returned)
                {
                    return returned;
                }

                foreach (var child in current.ChildOperations.Reverse())
                {
                    pending.Push(child);
                }
            }

            return null;
        }

        private static bool ReferencesAny(IOperation operation, LoopContext loop) =>
            operation.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(reference => loop.Declares(reference.Local));

        private static bool ReadsLoopElement(IOperation condition, ImmutableArray<LoopContext> loops) =>
            condition.DescendantsAndSelf().Any(operation => loops.Any(loop => ReadsElementOf(operation, loop)));

        private static bool ReadsForOrForEachElement(IOperation condition, ImmutableArray<LoopContext> loops) =>
            condition.DescendantsAndSelf().Any(operation => loops.Any(loop => !loop.IsWhileOrDo && ReadsElementOf(operation, loop)));

        private static bool ReadsElementOf(IOperation operation, LoopContext loop)
        {
            if (loop.IsForEach)
            {
                return operation is ILocalReferenceOperation reference && loop.Declares(reference.Local);
            }

            return operation switch
            {
                IArrayElementReferenceOperation element => element.Indices.Any(index => ReferencesAny(index, loop)),
                IPropertyReferenceOperation { Property.IsIndexer: true } indexer => indexer.Arguments.Any(argument => ReferencesAny(argument.Value, loop)),
                _ => false,
            };
        }

        // Both values come from IOperation.ConstantValue or IFieldSymbol.ConstantValue, untyped objects; this is where they are read and compared.
        [GuardBoundary]
        private static bool SameValue(object? first, object? second)
        {
            if (Equals(first, second))
            {
                return true;
            }

            if (ConstantReads.CompareNumbers(first, second) is { } exact)
            {
                return exact == 0;
            }

            return IsNumberValue(first) && IsNumberValue(second)
                && Convert.ToDouble(first, System.Globalization.CultureInfo.InvariantCulture)
                    .Equals(Convert.ToDouble(second, System.Globalization.CultureInfo.InvariantCulture));
        }

        // The value comes from IOperation.ConstantValue or IFieldSymbol.ConstantValue, an untyped object, and this is where its numeric type is read.
        [GuardBoundary]
        private static bool IsNumberValue(object? value) =>
            value is sbyte or byte or short or ushort or int or uint or long or ulong or float or double or decimal;

        // The tree is walked with a stack of its own: one level of it is one term of a long chain of operators, and a compiler thread
        // on Windows has too little stack for a call per level.
        private void Visit(IOperation body, ImmutableArray<LoopContext> bodyLoops)
        {
            var pending = new System.Collections.Generic.Stack<(IOperation Operation, ImmutableArray<LoopContext> Loops)>();
            pending.Push((body, bodyLoops));
            while (pending.Count > 0)
            {
                var (operation, loops) = pending.Pop();
                var childLoops = VisitOne(operation, loops);
                foreach (var child in operation.ChildOperations.Reverse())
                {
                    pending.Push((child, childLoops));
                }
            }
        }

        // What one operation adds, and the loops its children are in.
        private ImmutableArray<LoopContext> VisitOne(IOperation operation, ImmutableArray<LoopContext> loops)
        {
            var childLoops = loops;
            _loops = loops;
            switch (operation)
            {
                case IConditionalOperation conditional:
                    if (conditional.Syntax is IfStatementSyntax ifStatement)
                    {
                        var found = _guards.Count + _drops.Count + _narrowingOnly.Count;
                        VisitIf(conditional, ifStatement, loops);
                        if (found == _guards.Count + _drops.Count + _narrowingOnly.Count)
                        {
                            VisitBareSkip(conditional, ifStatement);
                        }
                    }
                    else
                    {
                        VisitConditionalExpression(conditional);
                    }

                    break;
                case ICoalesceOperation coalesce:
                    VisitCoalesce(coalesce);
                    break;
                case ISwitchOperation switchStatement:
                    VisitSwitch(switchStatement, loops);
                    break;
                case ISwitchExpressionOperation switchExpression:
                    VisitSwitchExpression(switchExpression);
                    break;
                case IInvocationOperation invocation:
                    VisitInvocation(invocation);
                    break;
                case ITryOperation tryOperation:
                    VisitTry(tryOperation);
                    break;
                case IForEachLoopOperation forEach:
                    childLoops = loops.Add(new LoopContext(forEach.Locals, isForEach: true, forEach.Collection));
                    break;
                case IForLoopOperation forLoop:
                    childLoops = loops.Add(new LoopContext(forLoop.Locals, isForEach: false, forLoop.Condition));
                    break;
                case IWhileLoopOperation whileLoop:
                    childLoops = AddWhileOrDoContext(loops, whileLoop.Condition, whileLoop.Body);
                    break;
                case IAnonymousFunctionOperation:
                case ILocalFunctionOperation:
                    childLoops = ImmutableArray<LoopContext>.Empty;
                    break;
                default:
                    break;
            }

            return childLoops;
        }

        private void AddGuard(
            SyntaxNode node,
            IOperation operation,
            Location location,
            string conditionText,
            GuardKind kind,
            ImmutableArray<IOperation> parts,
            bool firesWhenConditionFalse,
            ITypeSymbol? exceptionType,
            SiteColumns columns,
            ThrowHelperSummary? helper = null,
            bool narrowingOnly = false)
        {
            var shape = ShapeOf(node);
            _capReached = false;
            _exitStart = -1;
            var testsInput = false;
            var capReached = false;
            var undocumentedFilter = false;
            if (kind == GuardKind.Skip && !TryAnalyzeSkipGuard(operation, firesWhenConditionFalse, narrowingOnly, out testsInput, out capReached, out undocumentedFilter))
            {
                return;
            }

            var applied = ApplyOwnMeaningGuardRules(TraceRule.Apply(columns, kind, shape, testsInput), kind, operation, firesWhenConditionFalse);
            // A clamp with neither a range phrase nor a one-sided bound has no words for a Warning: it stays an Info whatever the proof of loss says, so no
            // input reaches WarningText with a clamp it cannot word.
            // A catch that loses the exception by returning, or by falling into a return that reads nothing it wrote, is a proven loss.
            var losesException = applied.Reported
                && operation is ICatchClauseOperation caught
                && (ExceptionPaths.LosesByReturning(caught, IsRecording) || ExceptionPaths.LosesByFallingThrough(caught, IsRecording));
            var unprovenMaybe = applied.Reported
                && ((columns.TraceUnproven is not null && !IsUnprovenFromKnownPredicateFilter(columns, kind, operation))
                    || (!losesException
                        && ((!undocumentedFilter && !IsCheckedLoss(kind, operation, firesWhenConditionFalse))
                            || (kind == GuardKind.Clamp && columns.Phrase is null && columns.OneSided is null)
                            || (kind == GuardKind.Replace && columns.Phrase is null))));
            var site = new GuardSite(
                node, operation, location, conditionText, kind, parts, firesWhenConditionFalse, exceptionType, _containing, _insideBoundary, exempt: false,
                applied with { CapReached = capReached && applied.Reported, LosesException = losesException, UnprovenMaybe = unprovenMaybe, UndocumentedFilter = undocumentedFilter, Root = kind == GuardKind.Replace && operation is ICoalesceOperation rooted ? CoalesceLeftRoot(rooted).Description : null }, helper);
            (narrowingOnly ? _narrowingOnly : _guards).Add(site);
        }

        private bool TryAnalyzeSkipGuard(
            IOperation operation,
            bool firesWhenConditionFalse,
            bool narrowingOnly,
            out bool testsInput,
            out bool capReached,
            out bool undocumentedFilter)
        {
            testsInput = false;
            capReached = false;
            undocumentedFilter = false;
            var region = operation is IConditionalOperation { Syntax: IfStatementSyntax } conditional ? BypassedRegionOf(conditional) : null;
            if (region is { Count: 0 } && narrowingOnly)
            {
                // An exit that bypasses nothing is no skip.
                return false;
            }

            if (region is { Count: > 0 } && operation is IConditionalOperation ending && _containing is IMethodSymbol recursive
                && RecursionEnd.Is(recursive, ending.Condition, firesWhenConditionFalse, region, callee => TryGetCompilationMethodBody(callee, out var calleeBody) ? calleeBody : null))
            {
                return false;
            }

            if (region is not null && IsBypassedResultOnlySkip(operation, firesWhenConditionFalse, region))
            {
                // Owner, 20 Dec (via Overwatch 18:59Z): "no branching paths, no narrowing". What the skip bypasses only puts the element, or a projection of it, into the method's result.
                // Owner, 20 Dec 21:05Z: such a method says what it picks in its documentation, which counts as the trace.
                if (FilterDocumentation.Has(_containing, _model.Compilation))
                {
                    return false;
                }

                undocumentedFilter = true;
            }

            var provenInput = TestsInput(operation, allowCap: false)
                || (region is not null && (region.Any(root => ReadsInput(root, depth: 0, allowCap: false))
                    || BranchDestroysFieldReadInRegion(operation, firesWhenConditionFalse, region)));
            if (provenInput)
            {
                testsInput = true;
                return true;
            }

            _capReached = false;
            var maybeInput = TestsInput(operation, allowCap: true) || (region is not null && region.Any(root => ReadsInput(root, depth: 0, allowCap: true)));
            testsInput = maybeInput;
            capReached = maybeInput && _capReached;
            if (capReached && _body is not null)
            {
                testsInput = DefiniteNarrowingRules.ReadsInputPastCap(_body, operation, region, _loops, _model.Compilation, _symbolFacts);
                capReached = false;
            }

            return true;
        }

        private bool IsBypassedResultOnlySkip(IOperation operation, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (region.Count == 0 || operation is not IConditionalOperation continuing)
            {
                return false;
            }

            if (_bareSkips.ContainsKey(continuing))
            {
                return BypassedOnlyFeedsResult(region);
            }

            var exiting = firesWhenConditionFalse ? continuing.WhenFalse : continuing.WhenTrue;
            var isKeptLocalReturn = exiting is not null && LocalOfTerminalReturn(exiting) is not null;
            return IsBareExitBranch(exiting)
                && (SkipExitOf(exiting) == SkipExit.Continue || isKeptLocalReturn)
                && BypassedOnlyFeedsResult(region, allowTerminalLocalReturn: isKeptLocalReturn);
        }

        private static bool IsBareExitBranch(IOperation? branch)
        {
            var current = branch;
            while (current is IBlockOperation block)
            {
                if (block.Operations is not [var only])
                {
                    return false;
                }

                current = only;
            }

            return current is IBranchOperation or IReturnOperation;
        }

        private bool IsUnprovenFromKnownPredicateFilter(SiteColumns columns, GuardKind kind, IOperation operation) =>
            kind == GuardKind.Replace
            && columns.TraceUnproven is { Reason: UnprovenReason.UnresolvedCall, Kind: UnprovenKind.Reason, Callee: null }
            && columns.TraceVia is { } traceVia
            && traceVia.StartsWith("flow=call-unfollowable: ", StringComparison.Ordinal)
            && operation is ICoalesceOperation
            {
                Parent: IReturnOperation
                {
                    Parent: IBlockOperation
                    {
                        Operations: [_],
                        Parent: IAnonymousFunctionOperation
                        {
                            Parent: IDelegateCreationOperation
                            {
                                Parent: IArgumentOperation
                                {
                                    Parent: IInvocationOperation asks,
                                },
                            },
                        },
                    },
                },
            } coalesce
            && IsHardcodedDefaultCoalesce(coalesce)
            && CoalesceLeftRootIsParameter(coalesce)
            && IsKnownPredicateConsumer(_model.Compilation, asks.TargetMethod.ReducedFrom ?? asks.TargetMethod);

        private static bool IsKnownPredicateConsumer(Compilation compilation, IMethodSymbol method) =>
            (string.Equals(method.Name, nameof(Enumerable.Where), StringComparison.Ordinal)
                && WellKnown.IsLibraryType(method.ContainingType, "System.Linq.Enumerable"))
            || (string.Equals(method.Name, "RemoveAll", StringComparison.Ordinal)
                && WellKnown.IsSdkType(compilation, method.ContainingType.OriginalDefinition, "System.Collections.Generic.List`1"));

        // The bypassed code only puts the loop's element, or a projection of it, into the collection the method returns: an Add-style call or a store
        // into an element of that collection, an index step, a local computed on the way. Anything else (a write elsewhere, a report, a total) is more.
        // A throw that refuses the element being read, behind a test with no effect, belongs to reading it and changes nothing for the others.
        private bool BypassedOnlyFeedsResult(System.Collections.Generic.List<IOperation> region, bool allowTerminalLocalReturn = false)
        {
            if (_body is null)
            {
                return false;
            }

            var holders = new System.Collections.Generic.List<ISymbol>();
            foreach (var statement in region)
            {
                foreach (var node in statement is IBlockOperation block ? block.Operations : System.Collections.Immutable.ImmutableArray.Create(statement))
                {
                    switch (node)
                    {
                        case IVariableDeclarationGroupOperation:
                            continue;
                        case IReturnOperation returned when allowTerminalLocalReturn && LocalOfTerminalReturn(returned) is not null:
                            continue;
                        case IConditionalOperation { WhenFalse: null } refusal when IsLoneThrow(refusal.WhenTrue) && YesNoAnswer.HasNoEffect(_model.Compilation, refusal.Condition):
                            continue;
                        case IExpressionStatementOperation { Operation: IInvocationOperation { Instance: { } instance } call } when CollectionStores.IsStore(call) && !HasImpureNonSdkArgumentCall(call):
                            if (ReferencedSymbol(ValidityTests.StripConversions(instance) ?? instance) is not { } added)
                            {
                                return false;
                            }

                            holders.Add(added);
                            continue;
                        case IExpressionStatementOperation { Operation: ISimpleAssignmentOperation { Target: IArrayElementReferenceOperation element } }:
                            if (ReferencedSymbol(ValidityTests.StripConversions(element.ArrayReference) ?? element.ArrayReference) is not { } stored)
                            {
                                return false;
                            }

                            holders.Add(stored);
                            continue;
                        default:
                            return false;
                    }
                }
            }

            return holders.Count > 0
                && holders.All(holder => _body.DescendantsAndSelf().OfType<IReturnOperation>().Any(returned => returned.ReturnedValue is { } value
                    && value.DescendantsAndSelf().Any(read => ReferencedSymbol(read) is { } symbol && SymbolEqualityComparer.Default.Equals(symbol, holder)))
                    || IsOutputOnlyParameter(holder));
        }

        private static bool IsLoneThrow(IOperation branch) => branch switch
        {
            IBlockOperation { Operations: [var only] } => IsLoneThrow(only),
            IExpressionStatementOperation statement => statement.Operation is IThrowOperation,
            _ => branch is IThrowOperation,
        };

        // A parameter the method only fills: an out parameter it assigns, or a collection parameter it only adds to (an Add-style call or a store into an element).
        // Any other use (a read, a Clear, a Count) means the method also works with what the collection holds, so it is not output-only.
        private bool IsOutputOnlyParameter(ISymbol holder)
        {
            if (holder is not IParameterSymbol parameter || _body is null)
            {
                return false;
            }

            foreach (var reference in _body.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Where(read => SymbolEqualityComparer.Default.Equals(read.Parameter, parameter)))
            {
                var fills = reference.Parent switch
                {
                    IInvocationOperation call => (ReferenceEquals(call.Instance, reference) && (CollectionStores.IsStore(call) || CollectionStores.IsDictionaryLookup(call)))
                        || false,
                    IArgumentOperation { Parent: IInvocationOperation fwd } =>
                        SymbolEqualityComparer.Default.Equals(fwd.TargetMethod.ContainingType?.OriginalDefinition, (_containing as IMethodSymbol)?.ContainingType?.OriginalDefinition)
                        && parameter.Type is { IsReferenceType: true, SpecialType: SpecialType.None },
                    IArrayElementReferenceOperation element => ReferenceEquals(element.ArrayReference, reference) && element.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, element),
                    ISimpleAssignmentOperation assignment => parameter.RefKind == RefKind.Out && ReferenceEquals(assignment.Target, reference),
                    _ => false,
                };
                if (!fills)
                {
                    return false;
                }
            }

            return true;
        }

        private bool HasImpureNonSdkArgumentCall(IInvocationOperation storeCall) =>
            storeCall.Arguments.Any(arg => arg.Value.DescendantsAndSelf().OfType<IInvocationOperation>().Any(inner =>
                !UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, inner.TargetMethod.ContainingAssembly)
                && !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsDeclaredInMetadata(inner.TargetMethod, _model.Compilation)
                && _symbolFacts?.IsPure(inner.TargetMethod) != true
                && !IsRestoredRecursionSetHelper(inner.TargetMethod, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))));

        private bool IsRestoredRecursionSetHelper(IMethodSymbol method, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            IMethodSymbol def = method.OriginalDefinition;
            if (!SiteColumnRules.CanInspectHelperBody(_model.Compilation, def, out IOperation? body) || body is null || !visited.Add(def))
            {
                return false;
            }

            foreach (IOperation node in body.DescendantsAndSelf())
            {
                if (node is IAwaitOperation or ILockOperation or IThrowOperation)
                {
                    return false;
                }

                if (node is ISimpleAssignmentOperation assign && assign.Target is not (ILocalReferenceOperation or IParameterReferenceOperation { Parameter.RefKind: RefKind.None }))
                {
                    return false;
                }

                if (node is ICoalesceAssignmentOperation coalesceAssign && coalesceAssign.Target is not (ILocalReferenceOperation or IParameterReferenceOperation { Parameter.RefKind: RefKind.None }))
                {
                    return false;
                }

                if (node is IInvocationOperation call && !IsAllowedRecursionSetCall(call, body, visited))
                {
                    return false;
                }
            }

            return true;
        }

        private bool IsAllowedRecursionSetCall(IInvocationOperation call, IOperation body, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            IMethodSymbol target = call.TargetMethod.OriginalDefinition;
            if (!UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(target, _model.Compilation))
            {
                if (!UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(target.ContainingType, "System.Collections.Generic.HashSet`1"))
                {
                    return true;
                }

                if (string.Equals(target.Name, "Remove", StringComparison.Ordinal))
                {
                    for (IOperation? anc = call.Parent; anc is not null; anc = anc.Parent)
                    {
                        if (anc is ITryOperation { Finally: not null } tryOp && tryOp.Finally.Syntax.Span.Contains(call.Syntax.Span))
                        {
                            return true;
                        }
                    }

                    return false;
                }

                return string.Equals(target.Name, "Add", StringComparison.Ordinal)
                    && call.Arguments.Length == 1
                    && HasMatchingFinallyRemove(body, call.Instance, call.Arguments[0].Value);
            }

            return _symbolFacts?.IsPure(target) == true
                || (DeepStack.HasSufficientExecutionStack()
                    ? IsRestoredRecursionSetHelper(target, visited)
                    : DeepStack.RunOnSufficientStack(() => IsRestoredRecursionSetHelper(target, visited)));
        }

        private static bool HasMatchingFinallyRemove(IOperation body, IOperation? setInstance, IOperation addedArg) =>
            setInstance is not null
            && ReferencedSymbol(setInstance) is { } setSym
            && body.DescendantsAndSelf().OfType<ITryOperation>().Any(t =>
                t.Finally is { } fin
                && fin.DescendantsAndSelf().OfType<IInvocationOperation>().Any(rem =>
                    string.Equals(rem.TargetMethod.Name, "Remove", StringComparison.Ordinal)
                    && rem.Instance is not null
                    && SymbolEqualityComparer.Default.Equals(ReferencedSymbol(rem.Instance), setSym)
                    && rem.Arguments.Length == 1
                    && SyntaxFactory.AreEquivalent(rem.Arguments[0].Value.Syntax, addedArg.Syntax, topLevel: false)));

        private SiteColumns ApplyOwnMeaningGuardRules(SiteColumns applied, GuardKind kind, IOperation operation, bool firesWhenConditionFalse)
        {
            if (!applied.Reported)
            {
                return applied;
            }

            if (kind == GuardKind.Reject && IsRejectAnswerItself(operation, firesWhenConditionFalse))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "answer-itself", Reported = false };
            }

            if (kind is GuardKind.Replace or GuardKind.Reject && operation is IConditionalOperation answering
                && ReturnedBy(firesWhenConditionFalse ? answering.WhenFalse : answering.WhenTrue) is { } answered
                && RuledAnswers.AnswersNotMine(_model.Compilation, _containing, answering, answered))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "not-mine", Reported = false };
            }

            if (kind != GuardKind.Skip)
            {
                return applied;
            }

            if (operation is IConditionalOperation { Syntax: IfStatementSyntax } draining
                && EmptyOwnCollection.Is(_model.Compilation, _containing, draining, firesWhenConditionFalse))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "empty-own-collection", Reported = false };
            }

            if (operation is IConditionalOperation passing && RuledAnswers.SkipsOnlyWhatWasRecorded(_model.Compilation, passing, firesWhenConditionFalse, IsRecording))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "recorded-at-source", Reported = false };
            }

            // The bypassed code only reports diagnostics built from the element (owner rule, 21 Dec): the filter shape of an analyzer callback.
            if (operation is IConditionalOperation { Syntax: IfStatementSyntax } reporting
                && ReportOnlyBypass.OnlyReports(reporting, BypassedRegionOf(reporting)))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "reports-only", Reported = false };
            }

            if (operation is IConditionalOperation { Syntax: IfStatementSyntax } answers
                && YesNoAnswer.Is(_model.Compilation, _containing, answers, RegionOf(answers)))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "yes-no-answer", Reported = false };
            }

            if (IsComputedOutParameterReturn(operation, firesWhenConditionFalse))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "computed-out-return", Reported = false };
            }

            if (IsExactIdempotentRelaxationContinue(operation, firesWhenConditionFalse)
                || IsStreamReadEofBreak(operation, firesWhenConditionFalse))
            {
                return applied with { Rule = TraceRule.OwnMeaningPrefix + "algorithmic-completion", Reported = false };
            }

            return applied;
        }

        private static IOperation? ReturnedBy(IOperation? branch) => branch switch
        {
            IBlockOperation { Operations.IsEmpty: false } block => ReturnedBy(block.Operations[^1]),
            IReturnOperation exit => exit.ReturnedValue,
            _ => null,
        };

        private bool IsRejectAnswerItself(IOperation operation, bool firesWhenConditionFalse)
        {
            if (firesWhenConditionFalse
                || _containing is not IMethodSymbol { ReturnsVoid: false, IsAsync: false } method
                || _effectiveReturnType?.SpecialType != SpecialType.System_Boolean
                || method.Parameters.Any(p => p.RefKind is RefKind.Out or RefKind.Ref)
                || operation is not IConditionalOperation { Syntax: IfStatementSyntax, WhenFalse: null } conditional
                || !IsBareBoolReturn(conditional.WhenTrue, expected: false))
            {
                return false;
            }

            var bypassed = BypassedRegionOf(conditional);
            if (bypassed.Count > 0 && bypassed.All(stmt => IsBareBoolReturn(stmt, expected: true)) && IsPureNumericOrFiniteComparison(conditional.Condition))
            {
                return true;
            }

            return !_loops.IsEmpty
                && ReadsLoopElement(conditional.Condition, _loops)
                && OutermostLoopOf(conditional) is { } topLoop
                && !LoopWritesExternalState(topLoop)
                && StatementsAfter(topLoop).FirstOrDefault() is { } afterLoop
                && (IsBareBoolReturn(afterLoop, expected: true) || AlwaysThrows(afterLoop, out _));
        }

        private static bool IsBareBoolReturn(IOperation operation, bool expected) =>
            operation switch
            {
                IBlockOperation when BlockShapes.LoneStatementOf(operation) is { } only => IsBareBoolReturn(only, expected),
                IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } val } =>
                    ValidityTests.StripConversions(val) is { } stripped
                    && (expected ? ConstantReads.IsTrue(stripped) : ConstantReads.IsFalse(stripped)),
                _ => false,
            };

        private static bool IsPureNumericOrFiniteComparison(IOperation condition)
        {
            foreach (var node in condition.DescendantsAndSelf())
            {
                if (node is IIsTypeOperation or IIsPatternOperation)
                {
                    return false;
                }

                if (node is IBinaryOperation binary
                    && (ValidityTests.IsNullConstant(ValidityTests.StripConversions(binary.LeftOperand))
                        || ValidityTests.IsNullConstant(ValidityTests.StripConversions(binary.RightOperand))))
                {
                    return false;
                }

                if (node is IInvocationOperation call && ReturnsBoolWithOut(call.TargetMethod))
                {
                    return false;
                }
            }

            return condition.DescendantsAndSelf().Any(node =>
                node is IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual }
                || (node is IInvocationOperation inv && ValidityTests.IsNumeric(inv.Arguments.FirstOrDefault()?.Value.Type)));
        }

        private static ILoopOperation? OutermostLoopOf(IOperation start)
        {
            ILoopOperation? outermost = null;
            for (var parent = start.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    break;
                }

                if (parent is ILoopOperation loop)
                {
                    outermost = loop;
                }
            }

            return outermost;
        }

        private bool LoopWritesExternalState(ILoopOperation topLoop)
        {
            foreach (var node in topLoop.DescendantsAndSelf())
            {
                if (!IsInsideNestedFunction(node, topLoop) && WriteTargetsOf(node).Any(target => !IsMethodLocalWriteTarget(target)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsMethodLocalWriteTarget(IOperation target)
        {
            var unwrapped = target is IDeclarationExpressionOperation declaration
                ? ValidityTests.StripConversions(declaration.Expression) ?? declaration.Expression
                : target;
            return unwrapped switch
            {
                ILocalReferenceOperation => true,
                IArrayElementReferenceOperation { ArrayReference: var arr } =>
                    ValidityTests.StripConversions(arr) is ILocalReferenceOperation localArr
                    && IsLocallyAllocatedScratch(localArr.Local),
                IPropertyReferenceOperation { Property.IsIndexer: true, Instance: var inst } =>
                    ValidityTests.StripConversions(inst) is ILocalReferenceOperation localInst
                    && IsLocallyAllocatedScratch(localInst.Local),
                _ => false,
            };
        }

        private bool IsLocallyAllocatedScratch(ILocalSymbol local)
        {
            if (local.DeclaringSyntaxReferences.IsEmpty
                || local.DeclaringSyntaxReferences[0].GetSyntax() is not VariableDeclaratorSyntax { Initializer.Value: { } init }
                || init is not (ObjectCreationExpressionSyntax or ImplicitObjectCreationExpressionSyntax or ArrayCreationExpressionSyntax or CollectionExpressionSyntax))
            {
                return false;
            }

            return _body is null
                || !_body.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Any(assign =>
                    ValidityTests.StripConversions(assign.Target) is ILocalReferenceOperation targetLocal
                    && SymbolEqualityComparer.Default.Equals(targetLocal.Local, local));
        }

        private bool IsUnprovenGuardMaybe(GuardKind kind, SiteShape shape, IOperation operation, bool firesWhenConditionFalse, bool capReached) =>
            capReached
            || (kind == GuardKind.Replace && (IsNullableStringAmbiguousPolarity() || IsUnprovenReplaceCondition(shape, operation)))
            || (kind == GuardKind.Clamp && IsZeroConditionalClamp(operation))
            || (kind == GuardKind.Skip && IsUnprovenSkipMaybe(operation, firesWhenConditionFalse));

        private bool IsUnprovenSkipMaybe(IOperation operation, bool firesWhenConditionFalse) =>
            !IsFilteredOwnConstantsSkip(operation, firesWhenConditionFalse)
            && IsUncheckedSkipShape(operation, firesWhenConditionFalse);

        private bool IsUncheckedSkipShape(IOperation operation, bool firesWhenConditionFalse) =>
            TestsLocalWithStringFallback(operation)
            || IsConstantOutParameterReturn(operation, firesWhenConditionFalse)
            || IsGeneratorCompletionYieldBreak(operation, firesWhenConditionFalse)
            || IsPartialIdempotentRelaxationContinue(operation, firesWhenConditionFalse)
            || IsAccumulatorOrMultiWriteLoopBreak(operation, firesWhenConditionFalse, _loops)
            || IsUncertainPreExitFastPath(operation, firesWhenConditionFalse)
            || IsUnprovenSkipCondition(operation, firesWhenConditionFalse);

        private static SiteShape ShapeOf(SyntaxNode node) => node switch
        {
            IfStatementSyntax or ConditionalExpressionSyntax => SiteShape.Condition,
            CatchClauseSyntax => SiteShape.Catch,
            SwitchStatementSyntax => SiteShape.ImplicitDefault,
            SwitchSectionSyntax or SwitchExpressionArmSyntax => SiteShape.Arm,
            _ => SiteShape.Expression,
        };

        // Lists a site that is no guard: an assertion, or an arm that reads the switched value.
        private void AddListed(SyntaxNode node, Location location, string conditionText, GuardKind kind, string failing, string rule, string trace = "none", string value = "none") =>
            _listed.Add(new ListedSite(node, location, conditionText, kind, _containing, new SiteColumns(failing, trace, value, rule, Reported: false)));

        // Spec 2.2: the tested value is an input when the test reads a parameter, anything read from one, or the loop's current element.
        private bool TestsInput(IOperation operation, bool allowCap) => operation switch
        {
            IConditionalOperation conditional => ReadsInput(conditional.Condition, depth: 0, allowCap),
            ISwitchOperation switchStatement => ReadsInput(switchStatement.Value, depth: 0, allowCap),
            ISwitchExpressionArmOperation { Parent: ISwitchExpressionOperation switchExpr } => ReadsInput(switchExpr.Value, depth: 0, allowCap),
            _ => false,
        };

        private bool ReadsInput(IOperation operation, int depth, bool allowCap) =>
            ReadsLoopElement(operation, _loops)
            || operation.DescendantsAndSelf().Any(node => node switch
            {
                IParameterReferenceOperation => true,
                ILocalReferenceOperation local => LocalReadsInput(local.Local, depth, allowCap) || (depth == 0 && LocalCarriesDestroyedField(local.Local)),
                _ => false,
            });

        // A local read from an input: the loop's own variable, or any write to it in the body (its initialiser, a later or compound
        // assignment, a deconstruction, an out or ref argument, a pattern binding) reads one. Past the depth cap the local counts as
        // an input, and the site says so.
        private bool LocalReadsInput(ILocalSymbol local, int depth, bool allowCap)
        {
            if (_loops.Any(loop => loop.Declares(local)))
            {
                return true;
            }

            if (depth >= AnalysisLimits.Current.InputDepth)
            {
                if (!allowCap)
                {
                    return false;
                }

                _capReached = true;
                return true;
            }

            if (!_following.Add(local))
            {
                return false;
            }

            try
            {
                return WritesOf(local).Any(write => ReadsInput(write.Value, depth + 1, allowCap));
            }
            finally
            {
                _following.Remove(local);
            }
        }

        // The entry: a read that starts at the operation itself, before any local was followed.
        private bool ReadsParameterOrDestroyedField(IOperation operation) =>
            ReadsParameterOrDestroyedField(operation, direct: true, new System.Collections.Generic.HashSet<ILocalSymbol>(SymbolEqualityComparer.Default));

        private bool ReadsParameterOrDestroyedField(IOperation operation, bool direct, System.Collections.Generic.HashSet<ILocalSymbol> followed) =>
            operation.DescendantsAndSelf().Any(node => node switch
            {
                IParameterReferenceOperation => true,
                ILocalReferenceOperation local => LocalReadsParameter(local.Local, followed) || (direct && LocalCarriesDestroyedField(local.Local)),
                _ => false,
            });

        // Each local is followed once, so the walk ends however long the chain of locals is.
        private bool LocalReadsParameter(ILocalSymbol local, System.Collections.Generic.HashSet<ILocalSymbol> followed) =>
            followed.Add(local)
            && DeepStack.RunOnSufficientStack(() => WritesOf(local).Any(write => ReadsParameterOrDestroyedField(write.Value, direct: false, followed)));

        private System.Collections.Generic.IReadOnlyList<(IOperation Operation, IOperation Value)> WritesOf(ILocalSymbol local)
        {
            if (_writes is null)
            {
                _writes = new(SymbolEqualityComparer.Default);
                if (_body is not null)
                {
                    foreach (var operation in _body.DescendantsAndSelf())
                    {
                        CollectWrites(operation);
                    }
                }
            }

            return _writes.TryGetValue(local, out var found) ? found : System.Array.Empty<(IOperation, IOperation)>();
        }

        private void AddWrite(ILocalSymbol local, IOperation operation, IOperation value)
        {
            // UGG override: UGG4003
            // Why: AddWrite is called only by CollectWrites, which WritesOf calls after it has set `_writes = new(...)`; nothing else reaches it.
            if (!_writes!.TryGetValue(local, out var list))
            {
                list = new System.Collections.Generic.List<(IOperation, IOperation)>();
                _writes[local] = list;
            }

            list.Add((operation, value));
        }

        private void CollectWrites(IOperation operation)
        {
            switch (operation)
            {
                case IVariableDeclaratorOperation { Initializer: { } initializer } declarator:
                    AddWrite(declarator.Symbol, operation, initializer.Value);
                    break;
                case ISimpleAssignmentOperation or ICompoundAssignmentOperation or ICoalesceAssignmentOperation or IDeconstructionAssignmentOperation:
                    var assignment = (IAssignmentOperation)operation;
                    foreach (var target in assignment.Target.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                    {
                        AddWrite(target.Local, operation, assignment.Value);
                    }

                    break;
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument when argument.Parent is { } call:
                    foreach (var target in argument.Value.DescendantsAndSelf().OfType<ILocalReferenceOperation>())
                    {
                        AddWrite(target.Local, operation, call);
                    }

                    break;
                case IDeclarationPatternOperation { DeclaredSymbol: ILocalSymbol declared }:
                    AddPatternWrite(declared, operation);
                    break;
                case IRecursivePatternOperation { DeclaredSymbol: ILocalSymbol recursive }:
                    AddPatternWrite(recursive, operation);
                    break;
                case IListPatternOperation { DeclaredSymbol: ILocalSymbol listed }:
                    AddPatternWrite(listed, operation);
                    break;
                case IForEachLoopOperation forEach:
                    foreach (var element in forEach.Locals)
                    {
                        AddWrite(element, operation, forEach.Collection);
                    }

                    break;
                default:
                    break;
            }
        }

        private void AddPatternWrite(ILocalSymbol bound, IOperation pattern)
        {
            if (PatternSource(pattern) is { } source)
            {
                AddWrite(bound, pattern, source);
            }
        }

        private static IOperation? PatternSource(IOperation pattern)
        {
            for (var parent = pattern.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case IIsPatternOperation isPattern:
                        return isPattern.Value;
                    case ISwitchOperation switchStatement:
                        return switchStatement.Value;
                    case ISwitchExpressionOperation switchExpression:
                        return switchExpression.Value;
                    default:
                        break;
                }
            }

            return null;
        }

        internal enum SkipExit
        {
            Return,
            Continue,
            Break,
        }

        internal static SkipExit? SkipExitOf(IOperation? branch) => branch switch
        {
            IBlockOperation block => block.Operations.IsEmpty ? null : SkipExitOf(block.Operations[block.Operations.Length - 1]),
            IReturnOperation { ReturnedValue: null } => SkipExit.Return,
            IBranchOperation { BranchKind: BranchKind.Continue } => SkipExit.Continue,
            IBranchOperation { BranchKind: BranchKind.Break } => SkipExit.Break,
            _ => null,
        };

        // The ruling (spec 2.2): a skip is traceless shape 2 when the code it bypasses reads an input, whatever its condition reads.
        private System.Collections.Generic.List<IOperation> BypassedRegionOf(IConditionalOperation conditional)
        {
            _exitStart = conditional.Syntax.SpanStart;
            return _bareSkips.TryGetValue(conditional, out var bare) ? BlockOperationsOf(bare) : RegionOf(conditional);
        }

        // How the failing side of a skip leaves, and the branch that does: a bare if has no such branch, and leaves as its twin would.
        private SkipExit? LeavesBy(IConditionalOperation conditional, bool firesWhenConditionFalse, out IOperation? exitingBranch)
        {
            if (_bareSkips.ContainsKey(conditional))
            {
                exitingBranch = null;
                return InnermostLoopOf(conditional) is null ? SkipExit.Return : SkipExit.Continue;
            }

            exitingBranch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (exitingBranch is not null && LocalOfTerminalReturn(exitingBranch) is not null)
            {
                // A branch that ends with `return kept;` where `kept` is the method's terminal local only means "stop here": it is a
                // silent skip, like `return;` in a void method.
                return SkipExit.Return;
            }
            return exitingBranch is null ? null : SkipExitOf(exitingBranch);
        }

        /// <summary>The code a skip's exit bypasses: what runs after the if, and the iterations a return or break leaves.</summary>
        internal static System.Collections.Generic.List<IOperation> RegionOf(IConditionalOperation conditional) =>
            BypassedRegion(conditional, SkipExitOf(conditional.WhenTrue) ?? SkipExitOf(conditional.WhenFalse) ?? SkipExit.Return);

        // return and yield break: every statement after the if up to the end of the body, at each enclosing loop that loop's whole body
        // and the statements after it. continue: the statements after the if up to the end of the loop's body. break: the loop's whole
        // body. A finally runs anyway, so it is never part of the region.
        internal static System.Collections.Generic.List<IOperation> BypassedRegion(IOperation start, SkipExit exit)
        {
            var region = new System.Collections.Generic.List<IOperation>();
            var current = start;
            while (current.Parent is { } parent)
            {
                switch (parent)
                {
                    case IBlockOperation block:
                        AddAfter(region, block.Operations, current);
                        break;
                    case ISwitchCaseOperation switchCase:
                        AddAfter(region, switchCase.Body, current);
                        break;
                    case ILoopOperation loop:
                        if (exit != SkipExit.Continue)
                        {
                            region.Add(loop.Body);

                            // The iterations not run read what the loop iterates over.
                            if (loop is IForEachLoopOperation forEach)
                            {
                                region.Add(forEach.Collection);
                            }
                            else if (loop is IForLoopOperation { Condition: { } condition })
                            {
                                region.Add(condition);
                            }
                            else if (loop is IWhileLoopOperation { Condition: { } whileCondition })
                            {
                                region.Add(whileCondition);
                            }
                        }

                        if (exit != SkipExit.Return)
                        {
                            return region;
                        }

                        break;
                    case ISwitchOperation when exit == SkipExit.Break:
                        return region;
                    case IAnonymousFunctionOperation:
                    case ILocalFunctionOperation:
                        return region;
                    default:
                        break;
                }

                current = parent;
            }

            return region;
        }

        private static void AddAfter(System.Collections.Generic.List<IOperation> region, ImmutableArray<IOperation> statements, IOperation current)
        {
            var index = statements.IndexOf(current);
            for (var i = index + 1; index >= 0 && i < statements.Length; i++)
            {
                region.Add(statements[i]);
            }
        }

        // A local that carries a field's content, where the field is destroyed on the way to the exit: the local is then the only
        // place the data survives, so skipping loses it (`var batch = _f.ToArray(); _f.Clear(); if (_off) return; Send(batch);`).
        private bool LocalCarriesDestroyedField(ILocalSymbol local)
        {
            if (_exitStart < 0)
            {
                return false;
            }

            foreach (var (operation, value) in WritesOf(local))
            {
                var from = (operation.Syntax.FirstAncestorOrSelf<StatementSyntax>() ?? operation.Syntax).Span.End;
                foreach (var field in value.DescendantsAndSelf().OfType<IFieldReferenceOperation>().Select(reference => reference.Field).Distinct(SymbolEqualityComparer.Default).OfType<IFieldSymbol>())
                {
                    if (IsDestroyedBetween(field, from, _exitStart))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool IsDestroyedBetween(IFieldSymbol field, int from, int to) =>
            _body is not null
            && _body.DescendantsAndSelf().Any(node =>
                node.Syntax.SpanStart >= from && node.Syntax.Span.End <= to && DestroysField(node, field));

        private bool DestroysField(IOperation node, IFieldSymbol field) => node switch
        {
            IAssignmentOperation assignment => RefersToField(assignment.Target, field),
            IIncrementOrDecrementOperation increment => RefersToField(increment.Target, field),
            IInvocationOperation invocation => (RefersToField(invocation.Instance, field)
                || invocation.Arguments.Any(argument => (argument.Parameter is { RefKind: RefKind.Ref or RefKind.Out } || (invocation.TargetMethod.IsExtensionMethod && argument.Parameter?.Ordinal == 0))
                    && RefersToField(argument.Value, field)))
                && _symbolFacts?.IsPure(invocation.TargetMethod) != true,
            _ => false,
        };

        private static bool RefersToField(IOperation? operation, IFieldSymbol field) =>
            operation is not null
            && operation.DescendantsAndSelf().OfType<IFieldReferenceOperation>().Any(reference => SymbolEqualityComparer.Default.Equals(reference.Field, field));

        private ExitInfo? ExitOf(IOperation? operation)
        {
            switch (operation)
            {
                case IBlockOperation block:
                    return block.Operations.IsEmpty ? null : ExitOf(block.Operations[block.Operations.Length - 1]);
                case IExpressionStatementOperation statement:
                    return ExitOf(statement.Operation);
                case IThrowOperation thrown:
                    return new ExitInfo(GuardKind.Refuse, ThrownType(thrown));
                case IReturnOperation returned:
                    return ExitOfReturn(returned);
                case IBranchOperation { BranchKind: BranchKind.Break or BranchKind.Continue }:
                    return new ExitInfo(GuardKind.Skip, exceptionType: null);
                case IInvocationOperation invocation:
                    return ExitOfInvocation(invocation);
                default:
                    return null;
            }
        }

        private static ExitInfo? ExitOfInvocation(IInvocationOperation invocation)
        {
            var method = invocation.TargetMethod;
            if (IsDoesNotReturn(invocation))
            {
                return new ExitInfo(GuardKind.Refuse, exceptionType: null);
            }

            return IsThrowHelper(invocation) ? new ExitInfo(GuardKind.Refuse, method.ContainingType) : null;
        }

        private ExitInfo? ExitOfReturn(IReturnOperation returned, bool fromCatch = false)
        {
            if (returned.Kind == OperationKind.YieldReturn)
            {
                return null;
            }

            var value = ValidityTests.StripConversions(returned.ReturnedValue);
            if (value is null)
            {
                return new ExitInfo(GuardKind.Skip, exceptionType: null);
            }

            // An early `return kept;` that hands back the same local the method returns on its terminal return only means "stop here":
            // it is the same as `return;` in a void method, so it is a silent skip, not a replace. Compare the locals as symbols, never
            // by name or text. Anything else (a constant, another variable, a new object) stays Replace or Reject.
            if (LocalOfTerminalReturn(returned) is not null)
            {
                return new ExitInfo(GuardKind.Skip, exceptionType: null);
            }

            var targetReturnType = fromCatch ? _returnType : _effectiveReturnType;
            var returnsFalse = targetReturnType?.SpecialType == SpecialType.System_Boolean && ConstantReads.IsFalse(value);
            var returnsNothing = IsNullableType(targetReturnType) && (ValidityTests.IsNullConstant(value) || value is IDefaultValueOperation);
            return new ExitInfo(returnsFalse || returnsNothing ? GuardKind.Reject : GuardKind.Replace, exceptionType: null);
        }

        private void VisitIf(IConditionalOperation conditional, IfStatementSyntax ifStatement, ImmutableArray<LoopContext> loops)
        {
            var condition = conditional.Condition;
            var thenExit = ExitOf(conditional.WhenTrue);
            var elseExit = conditional.WhenFalse is null ? null : ExitOf(conditional.WhenFalse);
            if (!loops.IsEmpty && TryRecordBestPerGroupDrop(conditional, ifStatement, loops))
            {
                return;
            }

            if (TryRecordStructuredFilterReturnFalseSkip(conditional, ifStatement, elseExit))
            {
                return;
            }

            if (ValidityTests.HoldsValidityTest(condition, (call, negated) => IsMemoLookup(conditional, call, negated))
                || FlagReplacementOf(conditional) is not null)
            {
                VisitValidityIf(conditional, ifStatement, thenExit, elseExit);
                return;
            }

            if (loops.IsEmpty || !ReadsForOrForEachElement(condition, loops) || ContainsMemoLookup(conditional))
            {
                if (!ContainsMemoLookup(conditional))
                {
                    VisitExitOnlySkip(conditional, ifStatement, thenExit, elseExit);
                }

                return;
            }

            if (IsDropExit(thenExit) || IsDropExit(elseExit))
            {
                RecordDropIfAny(conditional, ifStatement, thenExit, elseExit, loops);
            }
        }

        // PR-M1, M2 (owner, 23 Dec): `if (C) { R }` with nothing on the other side is the same skip as `if (!C) continue; R`, and gets the
        // same verdict. It is a skip only where R does something with the input that goes anywhere but into the method's own result or the
        // object's own fields. `if (!C) { } else { R }` is the same skip, with the empty side first.
        private void VisitBareSkip(IConditionalOperation conditional, IfStatementSyntax ifStatement)
        {
            if (BareBranchOf(conditional) is not { } branch
                || ifStatement.Parent is ElseClauseSyntax
                || ContainsMemoLookup(conditional))
            {
                return;
            }

            var region = BlockOperationsOf(branch);
            var handsAny = region.Any(statement => HandsInputOn(statement, conditional.Condition));
            var testsAmount = TestsTheAmountHandedOn(conditional.Condition, region);
            if (testsAmount || (!handsAny && (FilterDocumentation.Has(_containing, _model.Compilation) || !BypassedOnlyFeedsResult(region))))
            {
                return;
            }

            _bareSkips[conditional] = branch;
            var firesWhenConditionFalse = ReferenceEquals(branch, conditional.WhenTrue);
            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                GuardKind.Skip,
                Flatten(conditional.Condition),
                firesWhenConditionFalse,
                exceptionType: null,
                ColumnsOfIf(conditional, GuardKind.Skip, firesWhenConditionFalse, statementAfter: null),
                narrowingOnly: true);
        }

        // The one side of an if that does something, where the other side does nothing and neither one leaves.
        private IOperation? BareBranchOf(IConditionalOperation conditional)
        {
            if (IsEmptyOrUnrecordedCountBranch(conditional.WhenFalse))
            {
                return SkipExitOf(conditional.WhenTrue) is null ? conditional.WhenTrue : null;
            }

            return conditional.WhenFalse is { } other and not IConditionalOperation
                && SkipExitOf(other) is null
                && ExitOf(other) is null
                && IsEmptyOrUnrecordedCountBranch(conditional.WhenTrue)
                    ? other
                    : null;
        }

        private bool IsEmptyOrUnrecordedCountBranch(IOperation? branch)
        {
            if (branch is null)
            {
                return true;
            }

            var statements = BlockOperationsOf(branch);
            if (statements.Count == 0)
            {
                return true;
            }

            return statements.All(statement =>
                    statement is IExpressionStatementOperation { Operation: var expression }
                    && SiteColumnRules.IsCount(_model.Compilation, expression))
                && !TraceRule.IsTrace(SiteColumnRules.Of(_model.Compilation, "unknown", GuardKind.Skip, SiteColumnRules.Branch(branch), _returnType, value: null).Trace);
        }

        private static System.Collections.Generic.List<IOperation> BlockOperationsOf(IOperation branch) =>
            branch is IBlockOperation block ? block.Operations.ToList() : new System.Collections.Generic.List<IOperation> { branch };

        // A statement that calls something with the input, or on a part of it, and drops no record of its own: the call's receiver is not a
        // local the method builds, and the call is no log, print or throw.
        private bool HandsInputOn(IOperation statement, IOperation condition)
        {
            var outer = _loops;
            var pending = new System.Collections.Generic.List<(IOperation Operation, ImmutableArray<LoopContext> Loops)>
            {
                (statement, outer),
            };
            try
            {
                while (pending.Count > 0)
                {
                    int last = pending.Count - 1;
                    var (current, loops) = pending[last];
                    pending.RemoveAt(last);
                    if (current is IForEachLoopOperation loop)
                    {
                        pending.Add((loop.Body, loops.Add(new LoopContext(loop.Locals, isForEach: true, loop.Collection))));
                        continue;
                    }

                    if (current is IConditionalOperation or ILoopOperation or IBlockOperation)
                    {
                        PushLoopChildrenReversed(pending, current, loops);
                        continue;
                    }

                    _loops = loops;
                    if (StatementHandsInputOn(current, condition))
                    {
                        return true;
                    }
                }

                return false;
            }
            finally
            {
                _loops = outer;
            }
        }

        private static void PushLoopChildrenReversed(
            System.Collections.Generic.List<(IOperation Operation, ImmutableArray<LoopContext> Loops)> pending,
            IOperation node,
            ImmutableArray<LoopContext> loops)
        {
            int start = pending.Count;
            foreach (var child in node.ChildOperations)
            {
                pending.Add((child, loops));
            }

            for (int lo = start, hi = pending.Count - 1; lo < hi; lo++, hi--)
            {
                var temp = pending[lo];
                pending[lo] = pending[hi];
                pending[hi] = temp;
            }
        }

        private bool StatementHandsInputOn(IOperation statement, IOperation condition)
        {
            if (statement is not IExpressionStatementOperation { Operation: var expression })
            {
                return false;
            }

            expression = expression is IAwaitOperation awaited ? awaited.Operation : expression;
            expression = expression is IConditionalAccessOperation access ? access.WhenNotNull : expression;
            return expression is IInvocationOperation call
                && !(call.Instance is { } instance && ReferencedSymbol(ValidityTests.StripConversions(instance) ?? instance) is ILocalSymbol local && IsLocallyAllocatedScratch(local))
                && !(CollectionStores.IsStore(call) && !HasImpureNonSdkArgumentCall(call))
                && call.Arguments.Any(argument => argument.Value.DescendantsAndSelf().Any(node => node is IParameterReferenceOperation || (node is ILocalReferenceOperation read && ReadsLoopElement(read, _loops))))
                && !(TraceRule.IsTrace(SiteColumnRules.Of(_model.Compilation, condition.ToString(), GuardKind.Skip, System.Collections.Immutable.ImmutableArray.Create(statement), _returnType, null).Trace)
                    && !DoesWork(call.TargetMethod, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)));
        }

        // Whether the method does more than log, print or throw: it writes a field or a property, or calls something that does or that leaves
        // no record. On the skipping side none of that runs, so what it prints records nothing of the input passed over.
        private bool DoesWork(IMethodSymbol method, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            if (!visited.Add(method.OriginalDefinition) || !TryGetCompilationMethodBody(method, out var body) || body is null)
            {
                return false;
            }

            if (StateWrites.Of(body, null).Any(write => write.Symbol is IFieldSymbol or IPropertySymbol && !SiteColumnRules.IsCount(_model.Compilation, write.Node)))
            {
                return true;
            }

            return body.DescendantsAndSelf().OfType<IExpressionStatementOperation>().Any(statement =>
                statement.Operation is IInvocationOperation call
                && ((DeepStack.HasSufficientExecutionStack()
                        ? DoesWork(call.TargetMethod, visited)
                        : DeepStack.RunOnSufficientStack(() => DoesWork(call.TargetMethod, visited)))
                    || (!TryGetCompilationMethodBody(call.TargetMethod, out _)
                        && !TraceRule.IsTrace(SiteColumnRules.Of(_model.Compilation, "unknown", GuardKind.Skip, ImmutableArray.Create<IOperation>(statement), _returnType, null).Trace))));
        }

        // `if (bytes.Length > 0) sink.Write(bytes)`: for a failing input the call would have had nothing to do.
        private static bool TestsTheAmountHandedOn(IOperation condition, System.Collections.Generic.List<IOperation> region) =>
            ValidityTests.StripConversions(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.GreaterThan or BinaryOperatorKind.NotEquals } test
            && ValidityTests.StripConversions(test.LeftOperand) is IPropertyReferenceOperation { Instance: { } counted } amount
            && amount.Property.Type.SpecialType == SpecialType.System_Int32
            && ValidityTests.StripConversions(test.RightOperand) is { ConstantValue: { HasValue: true, Value: 0 } }
            && ReferencedSymbol(counted) is { } whole
            && region.All(statement => statement.DescendantsAndSelf().OfType<IArgumentOperation>().Any(argument => SymbolEqualityComparer.Default.Equals(ReferencedSymbol(ValidityTests.StripConversions(argument.Value) ?? argument.Value), whole)));

        private void RecordDropIfAny(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? thenExit, ExitInfo? elseExit, ImmutableArray<LoopContext> loops)
        {
            var condition = conditional.Condition;
            var divertsWhenFalse = !IsDropExit(thenExit);
            var dropExit = divertsWhenFalse ? elseExit : thenExit;
            var dropBranch = divertsWhenFalse ? conditional.WhenFalse : conditional.WhenTrue;
            var region = RegionOf(conditional);
            if (dropExit is null || dropBranch is null || IsSearchResultBreak(conditional, divertsWhenFalse, loops)
                || IsExistenceAnswer(conditional, dropBranch)
                || ReturnsTheElement(dropBranch, loops)
                || ReportOnlyBypass.OnlyReports(conditional, region))
            {
                return;
            }

            if (LastBranchOperation(dropBranch) is { BranchKind: BranchKind.Continue }
                && IsBareExitBranch(dropBranch)
                && BypassedOnlyFeedsResult(region))
            {
                if (!FilterDocumentation.Has(_containing, _model.Compilation))
                {
                    VisitExitOnlySkip(conditional, ifStatement, thenExit, elseExit);
                }

                return;
            }

            var rawColumns = SiteColumnRules.Of(_model.Compilation, SiteColumns.FailingName(ValidityTests.FailingSide(condition)), GuardKind.Skip, SiteColumnRules.Branch(dropBranch), _returnType, value: null);
            var dropColumns = TraceRule.ApplyToDrop(rawColumns);
            var unprovenDrop = dropColumns.Reported
                && (dropColumns.TraceUnproven is not null || IsDropUnprovenForWarning(conditional, dropExit, dropBranch, region, loops));
            _drops.Add(new DropSite(
                ifStatement,
                conditional,
                ifStatement.Condition.GetLocation(),
                ifStatement.Condition.ToString(),
                Flatten(condition),
                _containing,
                _insideBoundary,
                dropColumns with { UnprovenMaybe = unprovenDrop },
                leavesTheMethod: ReturnOf(dropBranch) is not null));
        }

        // A `for` goes through a collection by index where the test reads the element at the index and the loop's bound, directly or
        // through a local, reads a property of the same collection (its count or length).
        private bool GoesThroughByIndex(IOperation condition, LoopContext loop)
        {
            if (loop.IsForEach || loop.IsWhileOrDo || loop.Collection is not { } bound)
            {
                return false;
            }

            var collections = condition.DescendantsAndSelf()
                .Where(operation => ReadsElementOf(operation, loop))
                .Select(operation => operation switch
                {
                    IArrayElementReferenceOperation element => element.ArrayReference,
                    IPropertyReferenceOperation indexer => indexer.Instance,
                    _ => null,
                })
                .SelectMany(collection => collection is null ? Enumerable.Empty<ISymbol>() : StateWrites.Referenced(collection))
                .ToList();
            var bounds = bound.DescendantsAndSelf()
                .OfType<ILocalReferenceOperation>()
                .Where(read => !loop.Declares(read.Local))
                .SelectMany(read => WritesOf(read.Local).Select(write => write.Value))
                .Append(bound);
            return bounds.SelectMany(value => value.DescendantsAndSelf())
                .OfType<IPropertyReferenceOperation>()
                .Any(property => property is { Property.IsIndexer: false, Instance: { } instance }
                    && StateWrites.Referenced(instance).Any(symbol => collections.Contains(symbol, SymbolEqualityComparer.Default)));
        }

        /// <summary>The <c>return</c> the branch ends with, or null when it does not end with one.</summary>
        internal static IReturnOperation? ReturnOf(IOperation branch) => branch switch
        {
            IBlockOperation block => block.Operations.IsEmpty ? null : ReturnOf(block.Operations[block.Operations.Length - 1]),
            IReturnOperation { Kind: OperationKind.Return } returned => returned,
            _ => null,
        };

        // A return that hands back the loop's element, or a member read from it, is the method's answer: a search, which passes nothing over.
        private static bool ReturnsTheElement(IOperation branch, ImmutableArray<LoopContext> loops)
        {
            var value = ValidityTests.StripConversions(ReturnOf(branch)?.ReturnedValue);
            while (value is IMemberReferenceOperation { Instance: { } instance } && !loops.Any(loop => ReadsElementOf(value, loop)))
            {
                value = ValidityTests.StripConversions(instance);
            }

            return value is not null && loops.Any(loop => ReadsElementOf(value, loop));
        }

        // A branch that only exits (a bare return, continue, break or yield break) is a skip whatever its condition tests. It is a
        // narrowing site only: it never reaches Class 1 or Class 2, whose candidate set is the validity-test guards.
        private void VisitExitOnlySkip(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? thenExit, ExitInfo? elseExit)
        {
            var firesWhenConditionFalse = thenExit?.Kind != GuardKind.Skip;
            if ((firesWhenConditionFalse ? elseExit : thenExit)?.Kind != GuardKind.Skip)
            {
                _ = TryRecordEmptyLocalReturnReplace(conditional, ifStatement, thenExit, elseExit);
                return;
            }

            if (!firesWhenConditionFalse && conditional.WhenFalse is null && TryFindUnconditionalThrowAfter(StatementsAfter(conditional)) is not null)
            {
                return;
            }

            if (IsSearchResultBreak(conditional, firesWhenConditionFalse, _loops))
            {
                return;
            }

            var exitingBranch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (PreExitCoversAllBypassedOutputs(conditional, exitingBranch))
            {
                return;
            }

            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                GuardKind.Skip,
                Flatten(conditional.Condition),
                firesWhenConditionFalse,
                exceptionType: null,
                ColumnsOfIf(conditional, GuardKind.Skip, firesWhenConditionFalse, statementAfter: null),
                narrowingOnly: true);
        }

        // Spec 2.2: the then-branch falls through after writing the tested value, the variable its pattern binds, or a value
        // the code after the if reads in its place, whatever else the branch does.
        private static bool SubstitutesTestedValue(IConditionalOperation conditional) => FirstSubstitution(conditional) is not null;

        // The value the then-branch writes in place of the tested one, for the value column. Compound assignments (x += k) compute
        // from x rather than putting the constant k in place, so only simple assignments yield a direct replacement expression.
        private static IOperation? SubstitutedValue(IConditionalOperation conditional) =>
            FirstSubstitution(conditional) is ISimpleAssignmentOperation substitution
                ? substitution.Value
                : conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().FirstOrDefault()?.Value;

        private static IOperation? FirstSubstitution(IConditionalOperation conditional)
        {
            var relevant = new System.Collections.Generic.List<ISymbol>();
            foreach (var node in conditional.Condition.DescendantsAndSelf())
            {
                if (SymbolOf(node) is { } read)
                {
                    relevant.Add(read);
                }
                else if (node is IPropertyReferenceOperation property)
                {
                    relevant.Add(property.Property);
                }
                else if (node is IDeclarationPatternOperation { DeclaredSymbol: { } declared })
                {
                    relevant.Add(declared);
                }
            }

            var after = StatementsAfter(conditional);
            foreach (var node in conditional.WhenTrue.DescendantsAndSelf())
            {
                if (WrittenSymbolsOfMutation(node).Any(written => relevant.Any(symbol => SymbolEqualityComparer.Default.Equals(symbol, written))
                    || after.Any(operation => ReadsSymbol(operation, written))))
                {
                    return node;
                }
            }

            return null;
        }

        private static bool IsFailureExit(ExitInfo exit) => exit.Kind is GuardKind.Refuse or GuardKind.Reject;

        private static bool IsEmptyBlock(IOperation? operation) => operation is IBlockOperation { Operations.IsEmpty: true };

        private static bool HoldsTypeTest(IOperation? condition) =>
            ValidityTests.StripConversions(condition) switch
            {
                IIsTypeOperation => true,
                IIsPatternOperation { Pattern: ITypePatternOperation or IDeclarationPatternOperation or IRecursivePatternOperation or INegatedPatternOperation or IBinaryPatternOperation } => true,
                IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not => HoldsTypeTest(not.Operand),
                _ => false,
            };

        private static bool IsDropExit(ExitInfo? exit) => exit is not null && exit.Kind != GuardKind.Refuse;

        // Spec 2.2 and 19: only the exact form of "x ??= Create();" is unreported: a pure null test, no else, and a
        // then-branch holding the single assignment to the tested variable or field. The outer test of double-checked
        // locking is that form when its branch is a lock whose body is the exact form.
        internal static bool IsLazyInit(IConditionalOperation conditional) => IsExactLazyForm(conditional, required: null);

        private static bool IsExactLazyForm(IConditionalOperation conditional, ISymbol? required)
        {
            if (conditional.WhenFalse is not null)
            {
                return false;
            }

            var condition = ValidityTests.StripConversions(conditional.Condition);
            IOperation? tested = condition switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } binary when ValidityTests.IsNullConstant(binary.RightOperand) => binary.LeftOperand,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } binary when ValidityTests.IsNullConstant(binary.LeftOperand) => binary.RightOperand,
                IIsPatternOperation { Pattern: IConstantPatternOperation constant } isPattern when ValidityTests.IsNullConstant(constant.Value) => isPattern.Value,
                _ => null,
            };
            return tested is not null
                && ValidityTests.StripConversions(tested) is { } stripped
                && ReferencedSymbol(stripped) is { } symbol
                && (required is null || SymbolEqualityComparer.Default.Equals(required, symbol))
                && IsSingleAssignment(conditional.WhenTrue, symbol);
        }

        private static bool IsSingleAssignment(IOperation? operation, ISymbol symbol)
        {
            switch (operation)
            {
                case IBlockOperation when BlockShapes.LoneStatementOf(operation) is { } only:
                    return IsSingleAssignment(only, symbol);
                case IExpressionStatementOperation statement:
                    return statement.Operation is ISimpleAssignmentOperation assignment
                        && ReferencedSymbol(assignment.Target) is { } target
                        && SymbolEqualityComparer.Default.Equals(target, symbol);
                case ILockOperation lockOperation:
                    var body = BlockShapes.LoneStatementOf(lockOperation.Body) ?? lockOperation.Body;
                    return body is IConditionalOperation inner && IsExactLazyForm(inner, symbol);
                default:
                    return false;
            }
        }

        // The shape of a lookup that hands its result back through an out parameter and says by its bool return whether it found one.
        private static bool ReturnsBoolWithOut(IMethodSymbol method) =>
            method.ReturnType.SpecialType == SpecialType.System_Boolean && method.Parameters.Any(parameter => parameter.RefKind == RefKind.Out);

        private static bool ContainsMemoLookup(IConditionalOperation conditional) =>
            conditional.Condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                ReturnsBoolWithOut(call.TargetMethod)
                && IsMemoLookup(conditional, call, IsNegatedWithin(call, conditional.Condition)));

        private static bool IsNegatedWithin(IOperation operation, IOperation root)
        {
            var negated = false;
            if (ReferenceEquals(operation, root))
            {
                return false;
            }

            for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not })
                {
                    negated = !negated;
                }

                if (ReferenceEquals(parent, root))
                {
                    break;
                }
            }

            return negated;
        }

        private void VisitValidityIf(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? thenExit, ExitInfo? elseExit)
        {
            if (conditional.WhenFalse is null && ((thenExit is null && IsLazyInit(conditional)) || (thenExit is not null && IsFieldLazyCreation(conditional))))
            {
                return;
            }

            // Spec 2.2: what decides is what happens to the value on the failing branch. A branch that exits on the passing side
            // (a hit, a parsed value) is a success path; the failing side is then the code after the if, or it does work and
            // nothing is guarded. An unknown failing side keeps the branch that exits as the guard. A branch that throws or
            // returns false/null is never a success path: "null means fine" (a reason, an error) inverts the null
            // polarity, so that branch stays the guard whatever the test's side.
            var side = ValidityTests.FailingSide(conditional.Condition);
            ExitInfo? firing = null;
            IOperation? diverting = null;
            var firesWhenConditionFalse = false;
            if (thenExit is not null && elseExit is null)
            {
                (firing, diverting, firesWhenConditionFalse) = ResolveValidityThenExit(conditional, thenExit, side);
            }
            else if (thenExit is null && elseExit is not null)
            {
                firing = side == FailSide.WhenTrue && !IsFailureExit(elseExit) ? null : elseExit;
                firesWhenConditionFalse = true;
            }
            else if (thenExit is null && conditional.WhenFalse is null && side != FailSide.WhenFalse && !IsFieldTeardown(conditional) && (!IsUnrelatedBoolFlagWrite(conditional, side) || FlagReplacementOf(conditional) is not null) && (HoldsOnlyWrites(conditional.WhenTrue) || SubstitutesTestedValue(conditional)))
            {
                firing = new ExitInfo(GuardKind.Replace, exceptionType: null);
            }
            else if (thenExit is null && elseExit is null && IsEmptyBlock(conditional.WhenFalse) && HoldsTypeTest(conditional.Condition))
            {
                // Spec 2.1: the last else of a chain over types that does nothing skips the input.
                firing = new ExitInfo(GuardKind.Skip, exceptionType: null);
                firesWhenConditionFalse = true;
            }

            if (firing?.Kind == GuardKind.Skip && IsSearchResultBreak(conditional, firesWhenConditionFalse, _loops))
            {
                return;
            }

            // An UnreachableException or SwitchExpressionException states that the branch can't run: an assertion, not a guard.
            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            if (firing is null || ListIfAssertion(firing, ifStatement, span, side))
            {
                return;
            }

            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                firing.Kind,
                Flatten(conditional.Condition),
                firesWhenConditionFalse,
                firing.ExceptionType,
                ColumnsOfIf(conditional, firing.Kind, firesWhenConditionFalse, diverting));
            TryRecordCollectionCapReturnSkip(conditional, ifStatement, span, firing, firesWhenConditionFalse);
        }

        private void TryRecordCollectionCapReturnSkip(IConditionalOperation conditional, IfStatementSyntax ifStatement, TextSpan span, ExitInfo firing, bool firesWhenConditionFalse)
        {
            // UGG override: UGG4003
            // Why: ConditionReadsFieldCollectionCount sets collectionField exactly when it returns true (`return fieldSymbol is not null;`), and the `||` chain stops before the `!` when it returned false.
            if (firing.Kind != GuardKind.Replace
                || firesWhenConditionFalse
                || conditional.WhenFalse is not null
                || ReadsParameterOrDestroyedField(conditional.Condition)
                || !ConditionReadsFieldCollectionCount(conditional.Condition, out var collectionField)
                || !BypassedRegionMutatesFieldWithInput(conditional, collectionField!))
            {
                return;
            }

            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                GuardKind.Skip,
                Flatten(conditional.Condition),
                firesWhenConditionFalse: false,
                exceptionType: null,
                ColumnsOfIf(conditional, GuardKind.Skip, firesWhenConditionFalse: false, statementAfter: null),
                narrowingOnly: true);
        }

        private static bool ConditionReadsFieldCollectionCount(IOperation condition, out IFieldSymbol? fieldSymbol)
        {
            fieldSymbol = condition.DescendantsAndSelf()
                .OfType<IPropertyReferenceOperation>()
                .Where(IsSizeRead)
                .Select(prop => prop.Instance as IFieldReferenceOperation)
                .OfType<IFieldReferenceOperation>()
                .Select(instance => instance.Field)
                .FirstOrDefault();
            return fieldSymbol is not null;
        }

        private bool BypassedRegionMutatesFieldWithInput(IConditionalOperation conditional, IFieldSymbol field) =>
            BypassedRegionOf(conditional).Any(stmt =>
                stmt.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                    RefersToField(call.Instance, field)
                    && _symbolFacts?.IsPure(call.TargetMethod) != true
                    && call.Arguments.Any(arg => ReadsInput(arg.Value, depth: 0, allowCap: false))));

        // An UnreachableException or SwitchExpressionException states that the branch can't run: an assertion, listed, not a guard.
        private (ExitInfo? Firing, IOperation? Diverting, bool FiresWhenFalse) ResolveValidityThenExit(IConditionalOperation conditional, ExitInfo thenExit, FailSide side)
        {
            if (conditional.WhenFalse is null && !IsFailureExit(thenExit) && TryFindUnconditionalThrowAfter(StatementsAfter(conditional)) is { } unconditionalThrow)
            {
                return (unconditionalThrow.Exit, unconditionalThrow.Statement, true);
            }

            var nextStatement = conditional.WhenFalse is null ? StatementsAfter(conditional).FirstOrDefault() : null;
            var nextExit = ExitOf(nextStatement);
            var usesNext = side == FailSide.WhenFalse
                && !IsFailureExit(thenExit)
                && !(nextExit is null
                    && SkipExitOf(conditional.WhenTrue) == SkipExit.Continue
                    && ValidityTests.StripConversions(conditional.Condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd });
            return (usesNext ? nextExit : thenExit, usesNext ? nextStatement : null, usesNext);
        }

        private bool ListIfAssertion(ExitInfo firing, IfStatementSyntax ifStatement, TextSpan span, FailSide side)
        {
            var listed = firing.Kind == GuardKind.Refuse && IsLoudException(_model.Compilation, firing.ExceptionType);
            if (listed)
            {
                AddListed(ifStatement, Location.Create(ifStatement.SyntaxTree, span), ifStatement.Condition.ToString(), GuardKind.Refuse, SiteColumns.FailingName(side), TraceRule.Assertion, trace: "throws");
            }

            return listed;
        }

        private SiteColumns ColumnsOfIf(IConditionalOperation conditional, GuardKind kind, bool firesWhenConditionFalse, IOperation? statementAfter)
        {
            var branch = statementAfter ?? (firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue);
            var value = SiteColumnRules.ReturnedValueOf(branch) ?? SubstitutedValue(conditional);
            if (statementAfter is null && !firesWhenConditionFalse && FlagReplacementOf(conditional) is { } replacement)
            {
                // The flag only carries the condition to a later constant replacement: the replacing branch is the code that runs instead, its constant is the value.
                branch = replacement.Branch;
                value = replacement.Assignment.Value;
            }
            else if (kind == GuardKind.Replace
                && statementAfter is null
                && !firesWhenConditionFalse
                && conditional.WhenFalse is null
                && branch is not null
                && ValidityTests.StripConversions(value) is ILocalReferenceOperation returnedLocal
                && SymbolEqualityComparer.Default.Equals(returnedLocal.Local, TerminalReturnLocalUnchecked())
                && EmptyLocalValue(conditional, branch, returnedLocal.Local) is { } emptyValue)
            {
                value = emptyValue;
            }
            return SiteColumnRules.Of(_model.Compilation, SiteColumns.FailingName(ValidityTests.FailingSide(conditional.Condition)), kind, SiteColumnRules.Branch(branch), _returnType, value);
        }

        // Spec 2.1, memoization: the hit branch uses the value found, and the miss path stores under the same key into the
        // same collection. The miss path is the miss branch, or the statements after the if when there is no miss branch.
        private static bool IsMemoLookup(IConditionalOperation conditional, IInvocationOperation call, bool negated)
        {
            if (call.Instance is null
                || call.Arguments.FirstOrDefault(argument => argument.Parameter is { RefKind: not RefKind.Out }) is not { } keyArgument)
            {
                return false;
            }

            var found = call.Arguments
                .Where(argument => argument.Parameter is { RefKind: RefKind.Out })
                .Select(argument => OutSymbol(argument.Value))
                .FirstOrDefault(symbol => symbol is not null);
            if (found is null)
            {
                return false;
            }

            var hitBranch = negated ? conditional.WhenFalse : conditional.WhenTrue;
            var missBranch = negated ? conditional.WhenTrue : conditional.WhenFalse;
            var after = StatementsAfter(conditional);
            var hitPath = hitBranch is null ? after : ImmutableArray.Create(hitBranch);
            var missPath = missBranch is null ? after : ImmutableArray.Create(missBranch);
            return hitPath.Any(operation => ReadsSymbol(operation, found))
                && missPath.Any(operation => StoresUnder(operation, call.Instance, keyArgument.Value));
        }

        private static ImmutableArray<IOperation> StatementsAfter(IOperation statement)
        {
            if (statement.Parent is not IBlockOperation block)
            {
                return ImmutableArray<IOperation>.Empty;
            }

            var index = block.Operations.IndexOf(statement);
            return index < 0 ? ImmutableArray<IOperation>.Empty : block.Operations.RemoveRange(0, index + 1);
        }

        private static ISymbol? SymbolOf(IOperation? operation) => operation switch
        {
            ILocalReferenceOperation local => local.Local,
            IParameterReferenceOperation parameter => parameter.Parameter,
            IFieldReferenceOperation field => field.Field,
            _ => null,
        };

        private static ISymbol? OutSymbol(IOperation value)
        {
            var current = ValidityTests.StripConversions(value);
            return SymbolOf(current is IDeclarationExpressionOperation declaration ? declaration.Expression : current);
        }

        private static bool ReadsSymbol(IOperation operation, ISymbol symbol) =>
            operation.DescendantsAndSelf().Any(node => SymbolOf(node) is { } found && SymbolEqualityComparer.Default.Equals(found, symbol));

        private static bool SameExpression(IOperation? first, IOperation? second)
        {
            var left = ValidityTests.StripConversions(first);
            var right = ValidityTests.StripConversions(second);
            return left is not null && right is not null && SyntaxFactory.AreEquivalent(left.Syntax, right.Syntax, topLevel: false);
        }

        private static bool StoresUnder(IOperation operation, IOperation collection, IOperation key)
        {
            foreach (var node in operation.DescendantsAndSelf())
            {
                switch (node)
                {
                    case IInvocationOperation add
                        when CollectionStores.IsStore(add)
                            && add.Arguments.Length > 0
                            && SameExpression(add.Instance, collection)
                            && SameExpression(add.Arguments[0].Value, key):
                        return true;
                    case ISimpleAssignmentOperation { Target: IPropertyReferenceOperation { Property.IsIndexer: true } indexer }
                        when indexer.Arguments.Length > 0
                            && SameExpression(indexer.Instance, collection)
                            && SameExpression(indexer.Arguments[0].Value, key):
                        return true;
                    default:
                        break;
                }
            }

            return false;
        }

        private void VisitConditionalExpression(IConditionalOperation conditional)
        {
            if (conditional.Syntax is not ConditionalExpressionSyntax syntax)
            {
                return;
            }

            var whenTrue = ValidityTests.StripConversions(conditional.WhenTrue);
            var whenFalse = ValidityTests.StripConversions(conditional.WhenFalse);
            if (ValidityTests.HoldsValidityTest(conditional.Condition) && (whenTrue is IThrowOperation) != (whenFalse is IThrowOperation))
            {
                var thrown = whenTrue as IThrowOperation ?? whenFalse as IThrowOperation;
                if (thrown is not null && IsLoudException(_model.Compilation, ThrownType(thrown)))
                {
                    AddListed(syntax, thrown.Syntax.GetLocation(), syntax.Condition.ToString(), GuardKind.Refuse, SiteColumns.FailingName(ValidityTests.FailingSide(conditional.Condition)), TraceRule.Assertion, trace: "throws");
                }

                if (thrown is not null && !IsLoudException(_model.Compilation, ThrownType(thrown)))
                {
                    AddGuard(
                        syntax,
                        conditional,
                        thrown.Syntax.GetLocation(),
                        syntax.Condition.ToString(),
                        GuardKind.Refuse,
                        Flatten(conditional.Condition),
                        whenFalse is IThrowOperation,
                        ThrownType(thrown),
                        SiteColumns.Throwing(SiteColumns.FailingName(ValidityTests.FailingSide(conditional.Condition))));
                }

                return;
            }

            if (IsConditionalClamp(conditional, whenTrue, whenFalse))
            {
                AddConditionalClamp(conditional, syntax);
            }
            else if (TryAddLookupFallback(conditional, syntax, whenTrue, whenFalse))
            {
                return;
            }
            else if (IsReturnedNegativeSentinelTernary(conditional, whenTrue, whenFalse, out var firesWhenFalse))
            {
                AddGuard(
                    syntax,
                    conditional,
                    syntax.GetLocation(),
                    syntax.Condition.ToString(),
                    GuardKind.Replace,
                    Flatten(conditional.Condition),
                    firesWhenFalse,
                    exceptionType: null,
                    new SiteColumns(SiteColumns.NotApplicable, "none", "constant"),
                    narrowingOnly: true);
            }
        }

        // "c && map.TryGetValue(k, out var v) ? v : fallback" (or the negated form): the arm that is not the found value is the
        // value used in place of the missing one, a replace (spec 2.1: a Try* call is a validity test outside memoization; a
        // fallback never counts as a cache). A null or default fallback is left alone here: it carries no value of its own.
        private void AddConditionalClamp(IConditionalOperation conditional, ConditionalExpressionSyntax syntax) =>
            AddGuard(
                syntax,
                conditional,
                syntax.GetLocation(),
                syntax.ToString(),
                GuardKind.Clamp,
                Flatten(conditional.Condition),
                firesWhenConditionFalse: false,
                exceptionType: null,
                new SiteColumns(SiteColumns.NotApplicable, "none", "constant", OneSided: SiteColumnRules.OneSidedClamp(conditional)));

        private bool TryAddLookupFallback(IConditionalOperation conditional, ConditionalExpressionSyntax syntax, IOperation? whenTrue, IOperation? whenFalse)
        {
            if (LookupFallbackArm(conditional, whenTrue, whenFalse, out var fallbackOnFalse) is not { } fallback)
            {
                return false;
            }

            AddGuard(
                syntax,
                conditional,
                fallback.Syntax.GetLocation(),
                syntax.Condition.ToString(),
                GuardKind.Replace,
                Flatten(conditional.Condition),
                fallbackOnFalse,
                exceptionType: null,
                // The fallback is the default used when the key is absent (owner, 15 Dec 11:52:51Z: "It needs to throw a loud
                // warning at runtime that the default is used, at minimum."), whatever expression supplies it.
                new SiteColumns(SiteColumns.FailingName(ValidityTests.FailingSide(conditional.Condition)), "none", "default", Phrase: SiteColumnRules.ReplacementPhrase(fallback)),
                narrowingOnly: true);
            return true;
        }

        private static IOperation? LookupFallbackArm(IConditionalOperation conditional, IOperation? whenTrue, IOperation? whenFalse, out bool fallbackOnFalse)
        {
            fallbackOnFalse = false;
            if (whenTrue is null || whenFalse is null)
            {
                return null;
            }

            var outLocals = conditional.Condition.DescendantsAndSelf()
                .OfType<IInvocationOperation>()
                .Where(call => ReturnsBoolWithOut(call.TargetMethod))
                .SelectMany(call => call.Arguments)
                .Where(argument => argument.Parameter?.RefKind == RefKind.Out)
                .Select(argument => ValidityTests.StripConversions(argument.Value))
                .Select(value => value is IDeclarationExpressionOperation declaration ? declaration.Expression : value)
                .OfType<ILocalReferenceOperation>()
                .Select(reference => reference.Local)
                .ToList();
            if (outLocals.Count == 0)
            {
                return null;
            }

            bool IsFound(IOperation arm) => arm is ILocalReferenceOperation local && outLocals.Contains(local.Local, SymbolEqualityComparer.Default);
            if (IsFound(whenTrue) == IsFound(whenFalse))
            {
                return null;
            }

            fallbackOnFalse = IsFound(whenTrue);
            IOperation chosen = fallbackOnFalse ? whenFalse : whenTrue;
            return IsStoredDefault(chosen) ? chosen : null;
        }

        // The fallback is a value written in the code or held somewhere: a non-null constant other than a negative sentinel,
        // or a field, property, indexer or array element read on a stored value. Not counted: null, default and IntPtr.Zero (no value of their own); a negative sentinel
        // (the not-found answer); a parameter (the caller's own default); and anything computed (a call, a creation, an empty
        // collection, an assignment that stores what it computes: the memoization shape, spec 2.1).
        private static bool IsStoredDefault(IOperation fallback)
        {
            if (fallback.ConstantValue.HasValue)
            {
                return ConstantReads.IsNonNull(fallback) && !IsNegativeIntegerConstant(fallback);
            }

            return fallback switch
            {
                // The only static field of IntPtr and UIntPtr is Zero: a read of it is not a stored default value.
                IFieldReferenceOperation { Field: { IsStatic: true } field } when IsPointerSized(field.ContainingType) => false,
                IFieldReferenceOperation field => !ComputesValue(field.Instance),
                IPropertyReferenceOperation property => !ComputesValue(property.Instance),
                // One element of an array; a range of one is a new array.
                IArrayElementReferenceOperation { ArrayReference.Type: IArrayTypeSymbol array } element
                    when SymbolEqualityComparer.Default.Equals(array.ElementType, element.Type) => !ComputesValue(element.ArrayReference),
                _ => false,
            };
        }

        // A member read on a value the expression computes (a call's result, a new object) is a computed value, not a stored one.
        private static bool ComputesValue(IOperation? instance) =>
            instance is not null && instance.DescendantsAndSelf().Any(node => node is IInvocationOperation or IObjectCreationOperation or IAwaitOperation);

        private static bool IsPointerSized(ITypeSymbol? type) =>
            type?.SpecialType is SpecialType.System_IntPtr or SpecialType.System_UIntPtr;

        private bool IsReturnedNegativeSentinelTernary(IConditionalOperation conditional, IOperation? whenTrue, IOperation? whenFalse, out bool firesWhenFalse)
        {
            firesWhenFalse = false;
            if (whenTrue is null || whenFalse is null || !IsDirectlyReturned(conditional))
            {
                return false;
            }

            bool trueNeg = IsNegativeIntegerConstant(whenTrue) && !whenFalse.ConstantValue.HasValue;
            bool falseNeg = IsNegativeIntegerConstant(whenFalse) && !whenTrue.ConstantValue.HasValue;
            if (!trueNeg && !falseNeg)
            {
                return false;
            }

            if (conditional.Condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                    call.Arguments.Any(a => a.Parameter?.RefKind == RefKind.Out)))
            {
                return false;
            }

            firesWhenFalse = falseNeg;
            return ReadsInput(conditional.Condition, depth: 0, allowCap: false);
        }

        private static bool IsDirectlyReturned(IOperation operation)
        {
            IOperation? parent = operation.Parent;
            while (parent is IConversionOperation)
            {
                parent = parent.Parent;
            }

            return parent is IReturnOperation ret && ret.Kind == OperationKind.Return;
        }

        private static bool IsNegativeIntegerConstant(IOperation operation) =>
            operation.ConstantValue is { HasValue: true, Value: var val }
            && ValidityTests.IsNumeric(operation.Type)
            && !IsFloatingPointType(operation, operation.Type)
            && ConstantReads.CompareNumbers(val, 0) < 0;

        private static bool IsConditionalClamp(IConditionalOperation conditional, IOperation? whenTrue, IOperation? whenFalse)
        {
            if (ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual,
                } comparison
                || whenTrue is null
                || whenFalse is null)
            {
                return false;
            }

            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            if (left is null || right is null || left.ConstantValue.HasValue == right.ConstantValue.HasValue)
            {
                return false;
            }

            var constant = left.ConstantValue.HasValue ? left : right;
            var variable = left.ConstantValue.HasValue ? right : left;
            return (IsConstantArm(whenTrue, constant) && IsVariableArm(whenFalse, variable))
                || (IsConstantArm(whenFalse, constant) && IsVariableArm(whenTrue, variable));
        }

        private static bool IsConstantArm(IOperation arm, IOperation constant) =>
            arm.ConstantValue.HasValue && SameValue(arm.ConstantValue.Value, constant.ConstantValue.Value);

        private static bool IsVariableArm(IOperation arm, IOperation variable) =>
            !arm.ConstantValue.HasValue
            && (SyntaxFactory.AreEquivalent(arm.Syntax, variable.Syntax, topLevel: false)
                || (arm is IConditionalOperation nested && IsConditionalClamp(nested, ValidityTests.StripConversions(nested.WhenTrue), ValidityTests.StripConversions(nested.WhenFalse))));

        private static bool IsTypeArm(IPatternOperation pattern) => pattern switch
        {
            ITypePatternOperation => true,
            IDeclarationPatternOperation declaration => !declaration.MatchesNull,
            IRecursivePatternOperation { Syntax: RecursivePatternSyntax { Type: not null } } => true,
            INegatedPatternOperation negated => IsTypeArm(negated.Pattern),
            IBinaryPatternOperation binary => IsTypeArm(binary.LeftPattern) || IsTypeArm(binary.RightPattern),
            _ => false,
        };

        private static bool IsLoudException(Compilation compilation, ITypeSymbol? type)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsSdkType(compilation, current, "System.Diagnostics.UnreachableException")
                    || WellKnown.IsSdkType(compilation, current, "System.Runtime.CompilerServices.SwitchExpressionException"))
                {
                    return true;
                }
            }

            return false;
        }

        // A statement that is a call UGG reaches a logging, console or trace sink through: a known .NET logging API, or a callee in the analysed
        // code that reaches one on every path (one function, SiteColumnRules.IsLogging).
        private static bool IsLoggingStatement(IOperation statement) =>
            statement is IExpressionStatementOperation { Operation: IInvocationOperation invocation }
            && invocation.SemanticModel?.Compilation is { } compilation
            && SiteColumnRules.IsLogging(compilation, invocation);

        private static System.Collections.Generic.IEnumerable<IPatternOperation> SwitchPatterns(ISwitchOperation switchStatement) =>
            switchStatement.Cases.SelectMany(section => section.Clauses).OfType<IPatternCaseClauseOperation>().Select(clause => clause.Pattern);

        private static ISymbol? ReferencedSymbol(IOperation node) => node is IPropertyReferenceOperation property ? property.Property : SymbolOf(node);

        // Spec 2.1: a default that passes the switched value (or a value bound from it) on does work on it; one that
        // does not is a placeholder.
        private static bool ReadsSwitchedValue(IOperation expression, IOperation switched, System.Collections.Generic.IEnumerable<IPatternOperation> patterns)
        {
            var symbols = new System.Collections.Generic.List<ISymbol>();
            foreach (var node in switched.DescendantsAndSelf())
            {
                if (ReferencedSymbol(node) is { } symbol)
                {
                    symbols.Add(symbol);
                }
            }

            foreach (var pattern in patterns)
            {
                foreach (var node in pattern.DescendantsAndSelf())
                {
                    switch (node)
                    {
                        case IDeclarationPatternOperation { DeclaredSymbol: { } declared }:
                            symbols.Add(declared);
                            break;
                        case IRecursivePatternOperation { DeclaredSymbol: { } recursiveDeclared }:
                            symbols.Add(recursiveDeclared);
                            break;
                        default:
                            break;
                    }
                }
            }

            return expression.DescendantsAndSelf().Any(node =>
                (ReferencedSymbol(node) is { } read && symbols.Any(symbol => SymbolEqualityComparer.Default.Equals(symbol, read)))
                || SyntaxFactory.AreEquivalent(node.Syntax, switched.Syntax, topLevel: false));
        }

        private static bool CoversAll(IPatternOperation pattern) => pattern is IDiscardPatternOperation
            || pattern is IDeclarationPatternOperation { MatchesNull: true };

        private static void CollectCovered(IPatternOperation pattern, System.Collections.Generic.List<ITypeSymbol> types, System.Collections.Generic.List<object?> constants, ref bool coversAll)
        {
            switch (pattern)
            {
                case IDiscardPatternOperation:
                    coversAll = true;
                    break;
                case IDeclarationPatternOperation declaration:
                    if (declaration.MatchesNull)
                    {
                        coversAll = true;
                    }
                    else if (declaration.MatchedType is { } declared)
                    {
                        types.Add(declared);
                    }

                    break;
                case ITypePatternOperation typePattern:
                    types.Add(typePattern.MatchedType);
                    break;
                case IConstantPatternOperation { Value.ConstantValue: { HasValue: true } constant }:
                    constants.Add(constant.Value);
                    break;
                case IBinaryPatternOperation { OperatorKind: BinaryOperatorKind.Or } binary:
                    CollectCovered(binary.LeftPattern, types, constants, ref coversAll);
                    CollectCovered(binary.RightPattern, types, constants, ref coversAll);
                    break;
                default:
                    break;
            }
        }

        private static bool PrivateConstructorsOnly(INamedTypeSymbol type)
        {
            var explicitConstructors = type.InstanceConstructors.Where(constructor => !constructor.IsImplicitlyDeclared).ToList();
            return explicitConstructors.Count > 0 && explicitConstructors.All(constructor => constructor.DeclaredAccessibility == Accessibility.Private);
        }

        private static bool DerivesFromOrIs(ITypeSymbol type, ITypeSymbol baseType)
        {
            for (var current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current, baseType))
                {
                    return true;
                }
            }

            return false;
        }

        private static void CollectNested(INamedTypeSymbol type, System.Collections.Generic.List<INamedTypeSymbol> found)
        {
            foreach (var nested in type.GetTypeMembers())
            {
                found.Add(nested);
                CollectNested(nested, found);
            }
        }

        // Spec 2.1: only a closed set is provably covered: bool, or a hierarchy closed by construction (an abstract type
        // with private constructors whose nested derived types are all listed). Interfaces, open classes, enums, numbers
        // and strings are never closed.
        private static bool IsClosed(ISwitchOperation switchStatement)
        {
            var types = new System.Collections.Generic.List<ITypeSymbol>();
            var constants = new System.Collections.Generic.List<object?>();
            var coversAll = false;
            foreach (var section in switchStatement.Cases)
            {
                foreach (var clause in section.Clauses)
                {
                    if (clause is IPatternCaseClauseOperation { Guard: null } patternClause)
                    {
                        CollectCovered(patternClause.Pattern, types, constants, ref coversAll);
                    }
                    else if (clause is ISingleValueCaseClauseOperation { Value.ConstantValue: { HasValue: true } constant })
                    {
                        constants.Add(constant.Value);
                    }
                }
            }

            if (coversAll)
            {
                return true;
            }

            var valueType = switchStatement.Value.Type;
            if (valueType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable)
            {
                valueType = nullable.TypeArguments[0];
            }

            if (valueType is null)
            {
                return false;
            }

            if (valueType.SpecialType == SpecialType.System_Boolean)
            {
                return constants.Contains(true) && constants.Contains(false);
            }

            bool Covered(ITypeSymbol type) => types.Any(covering => DerivesFromOrIs(type, covering));
            if (Covered(valueType))
            {
                return true;
            }

            if (valueType is not INamedTypeSymbol { TypeKind: TypeKind.Class, IsAbstract: true } root || !PrivateConstructorsOnly(root))
            {
                return false;
            }

            var nested = new System.Collections.Generic.List<INamedTypeSymbol>();
            CollectNested(root, nested);
            var derived = nested.Where(type => !SymbolEqualityComparer.Default.Equals(type, root) && DerivesFromOrIs(type, root)).ToList();
            if (derived.Count == 0)
            {
                return false;
            }

            return derived.All(type => Covered(type) || (type.IsAbstract && PrivateConstructorsOnly(type)));
        }

        private static bool IsLoudDefault(Compilation compilation, ImmutableArray<IOperation> statements) =>
            !statements.IsEmpty
            && (statements[statements.Length - 1] as IThrowOperation ?? (statements[statements.Length - 1] as IExpressionStatementOperation)?.Operation as IThrowOperation) is { } thrown
            && IsLoudException(compilation, ThrownType(thrown));

        // Null for real work and for the loud forms; otherwise how the default arm leaves.
        private ExitInfo? ExitOfDefault(ImmutableArray<IOperation> statements)
        {
            if (statements.IsEmpty)
            {
                return new ExitInfo(GuardKind.Skip, exceptionType: null);
            }

            var last = statements[statements.Length - 1];
            if ((last as IThrowOperation ?? (last as IExpressionStatementOperation)?.Operation as IThrowOperation) is { } thrown && IsLoudException(_model.Compilation, ThrownType(thrown)))
            {
                return null;
            }

            var exit = ExitOf(last);
            return exit is null && statements.All(IsLoggingStatement) ? new ExitInfo(GuardKind.Skip, exceptionType: null) : exit;
        }

        // A switch whose every section returns a bool constant is a set-membership predicate; its default is the complement.
        private static bool IsMembershipPredicate(ISwitchOperation switchStatement) =>
            switchStatement.Cases.Length > 0
            && switchStatement.Cases.All(section =>
                section.Body is [IReturnOperation { ReturnedValue: { } returned }]
                && ValidityTests.StripConversions(returned) is { ConstantValue: { HasValue: true, Value: bool } });

        // Whether the default arm returns: the element it was given then does more than go unhandled.
        private static bool LeavesByDefault(ISwitchCaseOperation? defaultSection, ISwitchOperation switchStatement) =>
            defaultSection is not null
            && BodyWithoutClosingBreak(defaultSection, switchStatement).LastOrDefault() is { } last
            && ReturnOf(last) is not null;

        private static ImmutableArray<IOperation> BodyWithoutClosingBreak(ISwitchCaseOperation section, ISwitchOperation switchStatement)
        {
            var statements = section.Body;
            // UGG override: UGG7001
            // Why: the source of the 1 is the C# braced switch-section shape (`case X: { ... }`), where the section body holds one block operation.
            if (statements is [IBlockOperation block])
            {
                statements = block.Operations;
            }

            if (statements.Length > 0
                && statements[statements.Length - 1] is IBranchOperation { BranchKind: BranchKind.Break } closing
                && SymbolEqualityComparer.Default.Equals(closing.Target, switchStatement.ExitLabel))
            {
                statements = statements.RemoveAt(statements.Length - 1);
            }

            return statements;
        }

        // A default that returns a value reading the switched value (or computing from other parameters in a non-exhaustive switch) is dispatch: listed, not a guard.
        private bool ListDefault(ISwitchOperation switchStatement, ImmutableArray<IOperation> body, ExitInfo exit, SyntaxNode node, Location location, string text)
        {
            var returned = SiteColumnRules.ReturnedValueOf(body.LastOrDefault());
            var isDispatch = body.Any(statement => ReadsSwitchedValue(statement, switchStatement.Value, SwitchPatterns(switchStatement)))
                || (returned is not null && IsComputedParameterDispatch(switchStatement.Value.Type, SwitchPatterns(switchStatement), SwitchSingleValues(switchStatement), returned));
            var listed = exit.Kind == GuardKind.Replace && isDispatch;
            if (listed)
            {
                var read = SiteColumnRules.Of(_model.Compilation, "known", exit.Kind, body, _returnType, returned);
                AddListed(node, location, text, exit.Kind, "known", TraceRule.DispatchReadsSwitched, read.Trace, read.Value);
            }

            return listed;
        }

        private static System.Collections.Generic.IEnumerable<IOperation> SwitchSingleValues(ISwitchOperation switchStatement) =>
            switchStatement.Cases.SelectMany(section => section.Clauses).OfType<ISingleValueCaseClauseOperation>().Select(clause => clause.Value);

        // A default that throws UnreachableException or SwitchExpressionException is an assertion: listed, not a guard.
        private void ListLoudDefault(ExitInfo? exit, ImmutableArray<IOperation> body, SyntaxNode node, Location location, string text)
        {
            if (exit is null && IsLoudDefault(_model.Compilation, body))
            {
                AddListed(node, location, text, GuardKind.Refuse, "known", TraceRule.Assertion, trace: "throws");
            }
        }

        // Spec 2.1: a switch whose arms don't provably cover every value skips the rest; an explicit default that does
        // nothing, leaves or only logs is a skip, one that returns a fallback is a replace, one that does real work is
        // dispatch, and the loud forms (UnreachableException, SwitchExpressionException) are no guard.
        private void VisitSwitch(ISwitchOperation switchStatement, ImmutableArray<LoopContext> loops)
        {
            if (switchStatement.Syntax is not SwitchStatementSyntax syntax || IsMembershipPredicate(switchStatement))
            {
                return;
            }

            var isTypeSwitch = switchStatement.Cases.Any(section => section.Clauses.OfType<IPatternCaseClauseOperation>().Any(clause => IsTypeArm(clause.Pattern)));
            var defaultSection = switchStatement.Cases.FirstOrDefault(section => section.Clauses.Any(clause => clause is IDefaultCaseClauseOperation));
            ExitInfo? exit;
            SyntaxNode node;
            Location location;
            string text;
            var columns = new SiteColumns("known", "none", "none");
            if (defaultSection is null)
            {
                if (IsClosed(switchStatement) || IsClosedByPrecedingValidator(switchStatement))
                {
                    return;
                }

                exit = new ExitInfo(GuardKind.Skip, exceptionType: null);
                node = syntax;
                var end = syntax.CloseParenToken.IsMissing || syntax.CloseParenToken.RawKind == 0 ? syntax.Expression.Span.End : syntax.CloseParenToken.Span.End;
                location = Location.Create(syntax.SyntaxTree, TextSpan.FromBounds(syntax.SwitchKeyword.SpanStart, end));
                text = "switch (" + syntax.Expression + ")";
            }
            else
            {
                if (defaultSection.Syntax is not SwitchSectionSyntax section)
                {
                    return;
                }

                var body = BodyWithoutClosingBreak(defaultSection, switchStatement);
                exit = ExitOfDefault(body);
                node = section;
                var label = section.Labels.OfType<DefaultSwitchLabelSyntax>().FirstOrDefault();
                location = label?.GetLocation() ?? section.GetLocation();
                text = "switch (" + syntax.Expression + ") default";
                if (exit is null || ListDefault(switchStatement, body, exit, node, location, text))
                {
                    ListLoudDefault(exit, body, node, location, text);
                    return;
                }

                columns = SiteColumnRules.Of(_model.Compilation, "known", exit.Kind, body, _returnType, SiteColumnRules.ReturnedValueOf(body.LastOrDefault()));
            }

            if (exit.Kind == GuardKind.Skip && !isTypeSwitch && !loops.IsEmpty && ReadsLoopElement(switchStatement.Value, loops))
            {
                AddSwitchDrop(node, switchStatement, location, text, columns, LeavesByDefault(defaultSection, switchStatement));
                return;
            }

            AddGuard(node, switchStatement, location, text, exit.Kind, ImmutableArray<IOperation>.Empty, firesWhenConditionFalse: false, exit.ExceptionType, columns);
        }

        private void AddSwitchDrop(SyntaxNode node, ISwitchOperation switchStatement, Location location, string text, SiteColumns columns, bool leavesTheMethod)
        {
            var switchDropColumns = TraceRule.ApplyToDrop(columns);
            var unprovenSwitchDrop = switchDropColumns.Reported && !IsExhaustiveEnumSwitchWithoutDefault(switchStatement);
            _drops.Add(new DropSite(node, switchStatement, location, text, ImmutableArray.Create(switchStatement.Value), _containing, _insideBoundary, switchDropColumns with { UnprovenMaybe = unprovenSwitchDrop }, leavesTheMethod));
        }

        private static bool IsExhaustiveEnumSwitchWithoutDefault(ISwitchOperation switchStatement) =>
            !switchStatement.Cases.Any(section => section.Clauses.Any(clause => clause is IDefaultCaseClauseOperation))
            && IsExhaustiveEnumCoverage(switchStatement.Value.Type, SwitchPatterns(switchStatement), SwitchSingleValues(switchStatement));

        private bool IsClosedByPrecedingValidator(ISwitchOperation switchStatement)
        {
            if (ReferencedSymbol(ValidityTests.StripConversions(switchStatement.Value) ?? switchStatement.Value) is not { } switchedSymbol)
            {
                return false;
            }

            IOperation current = switchStatement;
            while (current.Parent is not null && current.Parent is not IBlockOperation)
            {
                current = current.Parent;
            }

            if (current.Parent is not IBlockOperation block)
            {
                return false;
            }

            var switchIndex = block.Operations.IndexOf(current);
            for (var i = switchIndex - 1; i >= 0; i--)
            {
                var earlier = block.Operations[i];
                if (earlier.DescendantsAndSelf().Any(node => WriteTargetsOf(node).Any(target => SymbolEqualityComparer.Default.Equals(ReferencedSymbol(target), switchedSymbol))))
                {
                    return false;
                }

                if (earlier is IExpressionStatementOperation { Operation: IInvocationOperation call }
                    && call.Arguments.Any(arg => SymbolEqualityComparer.Default.Equals(ReferencedSymbol(ValidityTests.StripConversions(arg.Value) ?? arg.Value), switchedSymbol))
                    && TryGetCompilationMethodBody(call.TargetMethod, out var helperBody)
                    && helperBody is not null
                    && helperBody.DescendantsAndSelf().OfType<IConditionalOperation>().Any(guard =>
                        guard.Condition.DescendantsAndSelf().OfType<INegatedPatternOperation>().Any()
                        && AlwaysThrows(guard.WhenTrue, out _)))
                {
                    return true;
                }
            }

            return false;
        }

        // Spec 2.1: a switch expression with no discard arm throws by itself when nothing matches; a discard arm that
        // throws something other than the loud forms is a refusal, one that yields a fallback is a replace.
        private void VisitSwitchExpression(ISwitchExpressionOperation switchExpression)
        {
            TryRecordFixedFieldBoolSwitchArmSkip(switchExpression);
            if (switchExpression.Arms.All(arm => ValidityTests.StripConversions(arm.Value) is { ConstantValue: { HasValue: true, Value: bool } }))
            {
                return;
            }

            foreach (var arm in switchExpression.Arms)
            {
                if (arm.Guard is not null || !CoversAll(arm.Pattern) || arm.Syntax is not SwitchExpressionArmSyntax syntax)
                {
                    continue;
                }

                var text = "switch (" + (switchExpression.Syntax as SwitchExpressionSyntax)?.GoverningExpression + ") _";
                var value = ValidityTests.StripConversions(arm.Value);
                if (value is IThrowOperation thrown)
                {
                    if (!IsLoudException(_model.Compilation, ThrownType(thrown)))
                    {
                        AddGuard(syntax, switchExpression, syntax.GetLocation(), text, GuardKind.Refuse, ImmutableArray<IOperation>.Empty, firesWhenConditionFalse: false, ThrownType(thrown), SiteColumns.Throwing("known"));
                    }
                    else
                    {
                        AddListed(syntax, syntax.GetLocation(), text, GuardKind.Refuse, "known", TraceRule.Assertion, trace: "throws");
                    }
                }
                else if (value is not null && (ReadsSwitchedValue(value, switchExpression.Value, switchExpression.Arms.Select(candidate => candidate.Pattern))
                    || IsComputedParameterDispatch(switchExpression.Value.Type, switchExpression.Arms.Where(a => a.Guard is null && !CoversAll(a.Pattern)).Select(a => a.Pattern), Enumerable.Empty<IOperation>(), value)))
                {
                    AddListed(
                        syntax,
                        syntax.GetLocation(),
                        text,
                        GuardKind.Replace,
                        "known",
                        TraceRule.DispatchReadsSwitched,
                        SiteColumnRules.TraceOf(_model.Compilation, GuardKind.Replace, SiteColumnRules.Branch(value), switchExpression.Type, branchIsValue: true),
                        SiteColumnRules.ValueOf(GuardKind.Replace, value));
                }
                else if (value is not null && !RuledAnswers.AnswersNotMine(_model.Compilation, _containing, switchExpression, value))
                {
                    var returnsNothing = ConstantReads.IsNull(value);
                    var kind = returnsNothing && IsNullableType(switchExpression.Type) ? GuardKind.Reject : GuardKind.Replace;
                    AddGuard(
                        syntax,
                        switchExpression,
                        syntax.GetLocation(),
                        text,
                        kind,
                        ImmutableArray<IOperation>.Empty,
                        firesWhenConditionFalse: false,
                        exceptionType: null,
                        SiteColumnRules.OfExpression(_model.Compilation, "known", kind, value, switchExpression.Type));
                }

                return;
            }
        }

        private void VisitCoalesce(ICoalesceOperation coalesce)
        {
            var whenNull = ValidityTests.StripConversions(coalesce.WhenNull);
            if (whenNull is not null
                && (RuledAnswers.KeepsEveryItem(_model.Compilation, coalesce) || RuledAnswers.AnswersNotMine(_model.Compilation, _containing, coalesce, whenNull)))
            {
                return;
            }

            if (whenNull is IThrowOperation loud && IsLoudException(_model.Compilation, ThrownType(loud)))
            {
                AddListed(coalesce.Syntax, loud.Syntax.GetLocation(), coalesce.Syntax.ToString(), GuardKind.Refuse, "known", TraceRule.Assertion, trace: "throws");
                return;
            }

            if (whenNull is IThrowOperation thrown)
            {
                AddGuard(
                    coalesce.Syntax,
                    coalesce,
                    thrown.Syntax.GetLocation(),
                    coalesce.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create(coalesce.Value),
                    firesWhenConditionFalse: false,
                    ThrownType(thrown),
                    SiteColumns.Throwing("known"));
                return;
            }

            if (whenNull is not null)
            {
                var columns = SiteColumnRules.OfCoalesce(_model.Compilation, coalesce, whenNull, _returnType, _isPackable);
                if (!string.Equals(columns.Value, "computed", StringComparison.Ordinal))
                {
                    AddGuard(
                        coalesce.Syntax,
                        coalesce,
                        coalesce.Syntax.GetLocation(),
                        coalesce.Syntax.ToString(),
                        GuardKind.Replace,
                        ImmutableArray.Create(coalesce.Value),
                        firesWhenConditionFalse: false,
                        exceptionType: null,
                        columns,
                        narrowingOnly: true);
                }
            }
        }

        // PR-M5 (owner, 23 Dec): `foreach (var x in xs.Where(C)) R` passes over what fails C as `if (!C) continue; R` does.
        private void VisitFilteredLoop(IInvocationOperation filter)
        {
            var applied = filter.TargetMethod.ReducedFrom ?? filter.TargetMethod;
            if (!string.Equals(applied.Name, nameof(Enumerable.Where), StringComparison.Ordinal)
                || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(applied.ContainingType, "System.Linq.Enumerable")
                || LoopOver(filter) is not { } loop
                || filter.Arguments.FirstOrDefault(argument => argument.Value.Type?.TypeKind == TypeKind.Delegate)?.Value is not { } predicate
                || predicate.DescendantsAndSelf().OfType<IAnonymousFunctionOperation>().FirstOrDefault() is not { } lambda
                || PredicateTest(lambda.Body) is not var (condition, rejected))
            {
                return;
            }

            var outer = _loops;
            _loops = outer.Add(new LoopContext(loop.Locals, isForEach: true, loop.Collection));
            var loopBody = BlockOperationsOf(loop.Body);
            var handsOn = loopBody.Any(statement => HandsInputOn(statement, condition));
            _loops = outer;
            var undocumentedOutputOnly = !handsOn
                && (rejected is null || IsBareExitBranch(rejected))
                && !FilterDocumentation.Has(_containing, _model.Compilation)
                && BypassedOnlyFeedsResult(loopBody);
            if (!handsOn && !undocumentedOutputOnly)
            {
                return;
            }

            var columns = TraceRule.Apply(
                SiteColumnRules.Of(_model.Compilation, SiteColumns.FailingName(FailSide.WhenFalse), GuardKind.Skip, SiteColumnRules.Branch(rejected), _returnType, value: null),
                GuardKind.Skip,
                SiteShape.Condition,
                testsInput: true);
            var undocumentedFilter = undocumentedOutputOnly && columns.Reported;
            _narrowingOnly.Add(new GuardSite(
                filter.Syntax, filter, filter.Syntax.GetLocation(), condition.Syntax.ToString(), GuardKind.Skip, Flatten(condition), firesWhenConditionFalse: true,
                exceptionType: null, _containing, _insideBoundary, exempt: false,
                columns with
                {
                    UndocumentedFilter = undocumentedFilter,
                    UnprovenMaybe = !undocumentedFilter && columns.Reported && (ConditionHasDictionaryLookup(condition) || ConditionHasSetContains(condition) || ConditionHasFloatingPointArithmeticComparison(condition)),
                }));
        }

        // What a predicate tests, and the branch that runs for what it rejects: `p => C`, or `p => { if (D) { ...; return false; } return true; }`.
        private static (IOperation Condition, IOperation? Rejected)? PredicateTest(IBlockOperation body)
        {
            var statements = body.Operations.Where(statement => statement is not IReturnOperation { IsImplicit: true, ReturnedValue: null }).ToList();
            return statements switch
            {
                [IReturnOperation { ReturnedValue: { } returned }] => (returned, null),
                [IConditionalOperation { WhenFalse: null } test, IReturnOperation { ReturnedValue: { } last }]
                    when ConstantReads.IsTrue(last) && BlockOperationsOf(test.WhenTrue).LastOrDefault() is IReturnOperation { ReturnedValue: { } early } && ConstantReads.IsFalse(early) => (test.Condition, test.WhenTrue),
                _ => null,
            };
        }

        // The foreach that goes over this sequence, directly or through the local that keeps it.
        private IForEachLoopOperation? LoopOver(IOperation sequence)
        {
            var current = sequence;
            while (current.Parent is IConversionOperation or IArgumentOperation { Parent: IInvocationOperation { TargetMethod.Name: nameof(Enumerable.Where) } })
            {
                current = current.Parent;
            }

            if (current.Parent is IForEachLoopOperation direct && ReferenceEquals(direct.Collection, current))
            {
                return direct;
            }

            return current.Parent is IVariableInitializerOperation { Parent: IVariableDeclaratorOperation { Symbol: { } kept } }
                ? _body?.DescendantsAndSelf().OfType<IForEachLoopOperation>().FirstOrDefault(loop => ValidityTests.StripConversions(loop.Collection) is ILocalReferenceOperation read && SymbolEqualityComparer.Default.Equals(read.Local, kept))
                : null;
        }

        private void VisitInvocation(IInvocationOperation invocation)
        {
            VisitFilteredLoop(invocation);
            var method = invocation.TargetMethod;
            if (IsDebugAssert(invocation))
            {
                return;
            }

            if (IsThrowHelper(invocation) || HasDoesNotReturnIf(invocation))
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    IsThrowHelper(invocation) ? method.ContainingType : null,
                    SiteColumns.Throwing("known"));
            }
            else if (_symbolFacts?.ThrowHelperOf(method) is { } helper)
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Refuse,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    helper.ExceptionType,
                    SiteColumns.Throwing("known"),
                    helper);
            }
            else if (IsClamp(invocation))
            {
                AddGuard(
                    invocation.Syntax,
                    invocation,
                    invocation.Syntax.GetLocation(),
                    invocation.Syntax.ToString(),
                    GuardKind.Clamp,
                    ImmutableArray.Create<IOperation>(invocation),
                    firesWhenConditionFalse: false,
                    exceptionType: null,
                    new SiteColumns(SiteColumns.NotApplicable, "none", SiteColumnRules.ClampValue(invocation), Phrase: SiteColumnRules.ClampRange(invocation), OneSided: SiteColumnRules.ClampRange(invocation) is null ? SiteColumnRules.OneSidedClamp(invocation) : null));
            }
        }

        private void VisitTry(ITryOperation tryOperation)
        {
            foreach (var clause in tryOperation.Catches)
            {
                if (clause.Syntax is not CatchClauseSyntax syntax || ExitOfCatch(clause) is not { } exit)
                {
                    continue;
                }

                var end = syntax.Declaration?.Span.End ?? syntax.CatchKeyword.Span.End;
                var span = TextSpan.FromBounds(syntax.CatchKeyword.SpanStart, end);
                AddGuard(
                    syntax,
                    clause,
                    Location.Create(syntax.SyntaxTree, span),
                    syntax.SyntaxTree.GetText().ToString(span),
                    exit.Kind,
                    ImmutableArray<IOperation>.Empty,
                    firesWhenConditionFalse: false,
                    exceptionType: null,
                    SiteColumnRules.Of(_model.Compilation, "known", exit.Kind, FilterAndHandler(clause), _returnType, FindReturn(clause.Handler)?.ReturnedValue));
            }
        }

        private bool IsRecording(IOperation part) =>
            TraceRule.IsTrace(SiteColumnRules.TraceOf(_model.Compilation, GuardKind.Swallow, ImmutableArray.Create(part), returnType: null, branchIsValue: false));

        // A `when` filter runs before the handler does: what it logs is recorded as much as what the handler logs.
        private static ImmutableArray<IOperation> FilterAndHandler(ICatchClauseOperation clause) =>
            clause.Filter is { } filter ? ImmutableArray.Create(filter, clause.Handler) : SiteColumnRules.Branch(clause.Handler);

        private ExitInfo? ExitOfCatch(ICatchClauseOperation clause)
        {
            if (clause.Handler.Syntax is not BlockSyntax block)
            {
                return null;
            }

            if (_model.AnalyzeControlFlow(block) is { EndPointIsReachable: true })
            {
                return new ExitInfo(GuardKind.Swallow, exceptionType: null);
            }

            if (FindReturn(clause.Handler) is { } returned)
            {
                var value = ValidityTests.StripConversions(returned.ReturnedValue);
                if (value is null || (EnclosingReturnTypeOf(returned)?.SpecialType == SpecialType.System_Boolean && ConstantReads.IsFalse(value)))
                {
                    return new ExitInfo(GuardKind.Swallow, exceptionType: null);
                }

                return ExitOfReturn(returned, fromCatch: true);
            }

            var last = ExitOf(clause.Handler);
            return last is { Kind: GuardKind.Skip } ? new ExitInfo(GuardKind.Swallow, exceptionType: null) : null;
        }

        private ITypeSymbol? EnclosingReturnTypeOf(IOperation operation)
        {
            for (var parent = operation.Parent; parent is not null; parent = parent.Parent)
            {
                switch (parent)
                {
                    case ILocalFunctionOperation localFn:
                        return EffectiveReturnType(_model.Compilation, localFn.Symbol.ReturnType);
                    case IAnonymousFunctionOperation anonFn:
                        return EffectiveReturnType(_model.Compilation, anonFn.Symbol.ReturnType);
                    default:
                        break;
                }
            }

            return _effectiveReturnType;
        }

        private bool TryRecordBestPerGroupDrop(IConditionalOperation conditional, IfStatementSyntax ifStatement, ImmutableArray<LoopContext> loops)
        {
            if (conditional.WhenFalse is not null
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp
                || ValidityTests.StripConversions(orOp.LeftOperand) is not IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var negated }
                || ValidityTests.StripConversions(negated) is not IInvocationOperation { Instance: { } dict } tryCall
                || !CollectionStores.IsDictionaryLookup(tryCall)
                || tryCall.Arguments.FirstOrDefault(a => a.Parameter is { RefKind: not RefKind.Out }) is not { } keyArg)
            {
                return false;
            }

            var heldSym = tryCall.Arguments
                .Where(a => a.Parameter is { RefKind: RefKind.Out })
                .Select(a => OutSymbol(a.Value))
                .FirstOrDefault(s => s is not null);
            if (heldSym is null
                || !ReadsSymbol(orOp.RightOperand, heldSym)
                || !ReadsLoopElement(orOp.RightOperand, loops)
                || !StoresUnder(conditional.WhenTrue, dict, keyArg.Value))
            {
                return false;
            }

            var rawColumns = SiteColumnRules.Of(_model.Compilation, "unknown", GuardKind.Skip, SiteColumnRules.Branch(conditional.WhenTrue), _returnType, value: null);
            var dropColumns = TraceRule.ApplyToDrop(rawColumns);
            _drops.Add(new DropSite(
                ifStatement,
                conditional,
                ifStatement.Condition.GetLocation(),
                ifStatement.Condition.ToString(),
                Flatten(conditional.Condition),
                _containing,
                _insideBoundary,
                dropColumns with { UnprovenMaybe = dropColumns.Reported },
                leavesTheMethod: false));
            return true;
        }

        private bool TryRecordStructuredFilterReturnFalseSkip(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? elseExit)
        {
            if (elseExit is not null
                || conditional.WhenFalse is not null
                || _containing is not IMethodSymbol { ReturnsVoid: false, IsAsync: false } method
                || method.ReturnType.SpecialType != SpecialType.System_Boolean
                || IsEqualityMethod(_model.Compilation, method)
                || method.Parameters.Any(p => p.RefKind is RefKind.Out or RefKind.Ref)
                || EnclosingLoopOfBreak(conditional) is not null
                || (_body is not null && _body.DescendantsAndSelf().Any(n => !IsInsideNestedFunction(n, _body) && n is ILoopOperation))
                || !IsBareReturnFalse(conditional.WhenTrue)
                || !ConditionComparesStructuredMember(conditional.Condition))
            {
                return false;
            }

            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                GuardKind.Skip,
                Flatten(conditional.Condition),
                firesWhenConditionFalse: false,
                exceptionType: null,
                new SiteColumns("unknown", "none", "none"),
                narrowingOnly: !ValidityTests.HoldsValidityTest(conditional.Condition));
            return true;
        }

        private static bool IsBareReturnFalse(IOperation branch) => branch switch
        {
            IBlockOperation when BlockShapes.LoneStatementOf(branch) is { } only => IsBareReturnFalse(only),
            IReturnOperation { Kind: OperationKind.Return, ReturnedValue: { } val } =>
                ValidityTests.StripConversions(val) is { } stripped && ConstantReads.IsFalse(stripped),
            _ => false,
        };

        private static bool ConditionComparesStructuredMember(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(IsStructuredMemberEquality);

        private static bool IsStructuredMemberEquality(IBinaryOperation binary)
        {
            if (binary.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals))
            {
                return false;
            }

            var left = ValidityTests.StripConversions(binary.LeftOperand);
            var right = ValidityTests.StripConversions(binary.RightOperand);
            if (left is null
                || right is null
                || ValidityTests.IsNullConstant(left)
                || ValidityTests.IsNullConstant(right)
                || (left.Type?.TypeKind != TypeKind.Enum && left.ConstantValue.HasValue && ConstantReads.CompareNumbers(left.ConstantValue.Value, 0) == 0)
                || (right.Type?.TypeKind != TypeKind.Enum && right.ConstantValue.HasValue && ConstantReads.CompareNumbers(right.ConstantValue.Value, 0) == 0))
            {
                return false;
            }

            return IsUserDefinedMemberRead(left) || IsUserDefinedMemberRead(right);
        }

        private static bool IsUserDefinedMemberRead(IOperation operation) => operation switch
        {
            IFieldReferenceOperation { Field: { IsStatic: false, ContainingType: { } ft } } =>
                operation.SemanticModel?.Compilation is { } compilation && UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(ft, compilation),
            IPropertyReferenceOperation { Property: { IsStatic: false, IsIndexer: false, ContainingType: { } pt } } property =>
                !IsSizeRead(property) && operation.SemanticModel?.Compilation is { } owner && UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(pt, owner),
            _ => false,
        };

        private bool IsDropUnproven(IConditionalOperation conditional, ExitInfo dropExit, IOperation dropBranch, ImmutableArray<LoopContext> loops)
        {
            var divertsWhenFalse = !ReferenceEquals(dropBranch, conditional.WhenTrue);
            if (IsGeneratorCompletionYieldBreak(conditional, divertsWhenFalse)
                || IsPartialIdempotentRelaxationContinue(conditional, divertsWhenFalse)
                || IsAccumulatorOrMultiWriteLoopBreak(conditional, divertsWhenFalse, loops))
            {
                return true;
            }

            var condition = conditional.Condition;
            if (dropExit.Kind != GuardKind.Skip
                || _effectiveReturnType is not { SpecialType: SpecialType.System_Void }
                || TestsEnumDiscriminator(condition)
                || ReadsOnlyLocalScratchArray(condition, loops)
                || PreExitStatements(dropBranch).Any(stmt => !IsLoggingStatement(stmt) && ReadsInput(stmt, depth: 0, allowCap: false))
                || (LastBranchOperation(dropBranch) is { BranchKind: BranchKind.Continue } && EnclosingLoopBodyExitsAfter(conditional)))
            {
                return true;
            }

            var matchedLoops = loops.Where(loop => condition.DescendantsAndSelf().Any(op => ReadsElementOf(op, loop))).ToList();
            return matchedLoops.Count > 0 && !matchedLoops.All(loop => ReadsDirectParameterSequence(condition, loop));
        }

        private bool ReadsDirectParameterSequence(IOperation condition, LoopContext loop)
        {
            if (loop.IsForEach)
            {
                return IsDirectParameterExpression(loop.Collection);
            }

            return condition.DescendantsAndSelf().Any(op => op switch
            {
                IArrayElementReferenceOperation element => element.Indices.Any(idx => ReferencesAny(idx, loop)) && IsDirectParameterExpression(element.ArrayReference),
                IPropertyReferenceOperation { Property.IsIndexer: true } indexer => indexer.Arguments.Any(arg => ReferencesAny(arg.Value, loop)) && IsDirectParameterExpression(indexer.Instance),
                _ => false,
            });
        }

        private bool IsDirectParameterExpression(IOperation? expression)
        {
            var stripped = ValidityTests.StripConversions(expression);
            if (stripped is IParameterReferenceOperation)
            {
                return true;
            }

            if (stripped is ILocalReferenceOperation { Local: var local })
            {
                var writes = WritesOf(local);
                return writes.Count > 0 && writes.All(w => ValidityTests.StripConversions(w.Value) is IParameterReferenceOperation);
            }

            return false;
        }

        private bool ReadsOnlyLocalScratchArray(IOperation condition, ImmutableArray<LoopContext> loops)
        {
            var matched = loops.Where(loop => condition.DescendantsAndSelf().Any(op => ReadsElementOf(op, loop))).ToList();
            if (matched.Count == 0 || matched.Any(loop => loop.IsForEach))
            {
                return false;
            }

            var arrays = condition.DescendantsAndSelf()
                .OfType<IArrayElementReferenceOperation>()
                .Where(el => matched.Any(loop => el.Indices.Any(idx => ReferencesAny(idx, loop))))
                .Select(el => ValidityTests.StripConversions(el.ArrayReference))
                .ToList();
            return arrays.Count > 0 && arrays.All(arr => arr is ILocalReferenceOperation { Local: var local } && IsScratchLocalArray(local));
        }

        private bool IsScratchLocalArray(ILocalSymbol local)
        {
            var writes = WritesOf(local);
            if (writes.Count == 0 || !writes.All(w => ValidityTests.StripConversions(w.Value) is IArrayCreationOperation { Initializer: null }))
            {
                return false;
            }

            return _body is null
                || !_body.DescendantsAndSelf().OfType<IAssignmentOperation>().Any(assign =>
                    ValidityTests.StripConversions(assign.Target) is IArrayElementReferenceOperation { ArrayReference: var arr }
                    && ValidityTests.StripConversions(arr) is ILocalReferenceOperation { Local: var targetLocal }
                    && SymbolEqualityComparer.Default.Equals(targetLocal, local)
                    && ReadsParameterOrDestroyedField(assign.Value));
        }

        private bool EnclosingLoopBodyExitsAfter(IConditionalOperation conditional)
        {
            if (conditional.Parent is not IBlockOperation { Parent: ILoopOperation } || EnclosingLoopOfBreak(conditional) is null)
            {
                return false;
            }

            foreach (var stmt in StatementsAfter(conditional))
            {
                if (stmt is IReturnOperation { Kind: OperationKind.Return }
                    || stmt is IBranchOperation { BranchKind: BranchKind.Break }
                    || AlwaysThrows(stmt, out _))
                {
                    return true;
                }

                if (MayExitWithoutThrowing(stmt))
                {
                    return false;
                }
            }

            return false;
        }

        private bool IsComputedParameterDispatch(
            ITypeSymbol? switchedType,
            System.Collections.Generic.IEnumerable<IPatternOperation> patterns,
            System.Collections.Generic.IEnumerable<IOperation> singleValues,
            IOperation returnedValue) =>
            string.Equals(SiteColumnRules.Classify(returnedValue), "computed", StringComparison.Ordinal)
            && IsNonExhaustiveEnum(switchedType, patterns, singleValues)
            && ReadsParameterOrDestroyedField(returnedValue);

        private static bool IsNonExhaustiveEnum(
            ITypeSymbol? switchedType,
            System.Collections.Generic.IEnumerable<IPatternOperation> patterns,
            System.Collections.Generic.IEnumerable<IOperation> singleValues)
        {
            var targetType = switchedType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                ? nullable.TypeArguments[0]
                : switchedType;
            return targetType is INamedTypeSymbol { TypeKind: TypeKind.Enum }
                && !IsExhaustiveEnumCoverage(targetType, patterns, singleValues);
        }

        private static bool IsExhaustiveEnumCoverage(
            ITypeSymbol? switchedType,
            System.Collections.Generic.IEnumerable<IPatternOperation> patterns,
            System.Collections.Generic.IEnumerable<IOperation> singleValues)
        {
            var targetType = switchedType is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable
                ? nullable.TypeArguments[0]
                : switchedType;
            if (targetType is not INamedTypeSymbol { TypeKind: TypeKind.Enum } enumType)
            {
                return false;
            }

            var types = new System.Collections.Generic.List<ITypeSymbol>();
            var constants = new System.Collections.Generic.List<object?>();
            var coversAll = false;
            foreach (var pattern in patterns)
            {
                CollectCovered(pattern, types, constants, ref coversAll);
            }

            foreach (var val in singleValues)
            {
                if (val.ConstantValue.HasValue)
                {
                    constants.Add(val.ConstantValue.Value);
                }
            }

            var members = enumType.GetMembers().OfType<IFieldSymbol>().Where(field => field.HasConstantValue).ToList();
            return members.Count > 0 && members.All(member => HasEnumMemberConstant(constants, member));
        }

        // The constants come from IOperation.ConstantValue and the member's from IFieldSymbol.ConstantValue, untyped objects, and SameValue reads them.
        [GuardBoundary]
        private static bool HasEnumMemberConstant(System.Collections.Generic.List<object?> constants, IFieldSymbol member) =>
            constants.Any(constant => SameValue(constant, member.ConstantValue));

        // Overwatch ruling 20 Dec (CC-0486): a flag that only carries a condition to a later constant replacement of the value the condition tests is one Replace
        // with it. It holds when the flag is a local bool; its writes other than the initialiser sit in branches of conditions that test the symbol; every read of it is
        // a condition whose branch assigns a constant to that symbol; and it is never returned, stored, passed on or read elsewhere.
        private (IOperation Branch, ISimpleAssignmentOperation Assignment)? FlagReplacementOf(IConditionalOperation conditional)
        {
            if (_body is null || FailSideIsKnown(conditional))
            {
                return null;
            }

            var writes = conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().ToList();
            if (writes.Count == 0
                || !HoldsOnlyWrites(conditional.WhenTrue)
                || ValidityTests.StripConversions(writes[0].Target) is not ILocalReferenceOperation { Local: { Type.SpecialType: SpecialType.System_Boolean } flag }
                || writes.Any(w => ValidityTests.StripConversions(w.Target) is not ILocalReferenceOperation { Local: var other } || !SymbolEqualityComparer.Default.Equals(other, flag)))
            {
                return null;
            }

            ISymbol? replaced = null;
            IOperation? replacingBranch = null;
            ISimpleAssignmentOperation? replacing = null;
            foreach (var reference in _body.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Where(r => SymbolEqualityComparer.Default.Equals(r.Local, flag)))
            {
                if (reference.Parent is ISimpleAssignmentOperation assignment && ReferenceEquals(assignment.Target, reference))
                {
                    // A write: it must sit in the then-branch of a condition that tests the replaced symbol (checked below once the symbol is known).
                    continue;
                }

                var read = reference.Parent is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not } not ? not : (IOperation)reference;
                if (read.Parent is not IConditionalOperation { Syntax: IfStatementSyntax } reading || !ReferenceEquals(reading.Condition, read))
                {
                    return null;
                }

                var branch = reading.WhenTrue;
                var constantWrite = branch.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().FirstOrDefault(w => w.Value.ConstantValue.HasValue && ReferencedSymbol(ValidityTests.StripConversions(w.Target) ?? w.Target) is not null);
                if (constantWrite is null
                    || ReferencedSymbol(ValidityTests.StripConversions(constantWrite.Target) ?? constantWrite.Target) is not { } target
                    || (replaced is not null && !SymbolEqualityComparer.Default.Equals(replaced, target)))
                {
                    return null;
                }

                replaced = target;
                replacingBranch = branch;
                replacing = constantWrite;
            }

            if (replaced is null || replacing is null || replacingBranch is null)
            {
                return null;
            }

            if (!FlagWritesSitUnderTests(_body, flag, replaced))
            {
                return null;
            }

            return (replacingBranch, replacing);
        }

        // Every write of the flag (but the declaration's initialiser) sits in a branch of a condition that tests the symbol.
        private static bool FlagWritesSitUnderTests(IOperation body, ILocalSymbol flag, ISymbol replaced)
        {
            foreach (var write in body.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Where(w => ValidityTests.StripConversions(w.Target) is ILocalReferenceOperation { Local: var local } && SymbolEqualityComparer.Default.Equals(local, flag)))
            {
                var tested = false;
                for (var up = write.Parent; up is not null; up = up.Parent)
                {
                    if (up is IConditionalOperation owner && owner.Condition.DescendantsAndSelf().Any(node => ReferencedSymbol(node) is { } s && SymbolEqualityComparer.Default.Equals(s, replaced)))
                    {
                        tested = true;
                        break;
                    }
                }

                if (!tested)
                {
                    return false;
                }
            }

            return true;
        }

        private static bool FailSideIsKnown(IConditionalOperation conditional) => ValidityTests.FailingSide(conditional.Condition) != FailSide.Unknown;

        private static bool IsUnrelatedBoolFlagWrite(IConditionalOperation conditional, FailSide side)
        {
            if (side != FailSide.Unknown)
            {
                return false;
            }

            var testedSymbols = conditional.Condition.DescendantsAndSelf()
                .Select(ReferencedSymbol)
                .Where(s => s is not null)
                .ToList();
            var writes = conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().ToList();
            return writes.Count > 0
                && HoldsOnlyWrites(conditional.WhenTrue)
                && writes.All(w =>
                    ValidityTests.StripConversions(w.Target) is ILocalReferenceOperation { Local: { Type.SpecialType: SpecialType.System_Boolean } flag }
                    && !testedSymbols.Any(s => SymbolEqualityComparer.Default.Equals(s, flag)));
        }

        private bool IsUnprovenReplaceCondition(SiteShape shape, IOperation operation)
        {
            if (shape != SiteShape.Condition || operation is not IConditionalOperation { Syntax: IfStatementSyntax } conditional)
            {
                return false;
            }

            if (ValidityTests.FailingSide(conditional.Condition) != FailSide.Unknown)
            {
                return false;
            }

            return _effectiveReturnType?.SpecialType == SpecialType.System_Boolean
                || IsFloatingPointType(operation, _effectiveReturnType)
                || IsExactNumericEqualityCondition(conditional.Condition)
                || IsThreeWayOrderingComparator();
        }

        private bool IsThreeWayOrderingComparator()
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the two-operand comparator signature (`Compare(T left, T right)`), which compares two values of the same type.
            if (_body is null
                || _containing is not IMethodSymbol { ReturnsVoid: false } method
                || method.ReturnType.SpecialType != SpecialType.System_Int32
                || !(WellKnown.ImplementsSdkInterface(_model.Compilation, method, "System.IComparable`1", "System.IComparable", "System.Collections.Generic.IComparer`1", "System.Collections.IComparer")
                    || (method.Parameters is [var left, var right] && SymbolEqualityComparer.Default.Equals(left.Type, right.Type))))
            {
                return false;
            }

            bool hasMinusOne = false;
            bool hasPlusOne = false;
            foreach (var ret in _body.DescendantsAndSelf().OfType<IReturnOperation>())
            {
                if (ret.Kind != OperationKind.Return || ret.ReturnedValue is not { } val)
                {
                    continue;
                }

                var stripped = ValidityTests.StripConversions(val);
                if (stripped is { ConstantValue.HasValue: true } c)
                {
                    hasMinusOne |= ConstantReads.CompareNumbers(c.ConstantValue.Value, -1) == 0;
                    hasPlusOne |= ConstantReads.CompareNumbers(c.ConstantValue.Value, 1) == 0;
                }
            }

            return hasMinusOne && hasPlusOne;
        }

        private bool IsStreamReadEofBreak(IOperation operation, bool firesWhenConditionFalse)
        {
            if (operation is not IConditionalOperation conditional || EnclosingLoopOfBreak(conditional) is null)
            {
                return false;
            }

            var branch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (branch is null || SkipExitOf(branch) != SkipExit.Break)
            {
                return false;
            }

            if (ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual,
                } cmp)
            {
                return false;
            }

            var left = ValidityTests.StripConversions(cmp.LeftOperand);
            var right = ValidityTests.StripConversions(cmp.RightOperand);
            var localOp = left is { ConstantValue.HasValue: true } ? right : (right is { ConstantValue.HasValue: true } ? left : null);
            var constOp = ReferenceEquals(localOp, left) ? right : left;
            if (localOp is not ILocalReferenceOperation { Local: var local }
                || constOp is not { ConstantValue.HasValue: true }
                || ConstantReads.CompareNumbers(constOp.ConstantValue.Value, 0) != 0)
            {
                return false;
            }

            var writes = WritesOf(local);
            return writes.Count > 0 && writes.All(w => IsStreamOrReaderReadCall(w.Value));
        }

        private static bool IsStreamOrReaderReadCall(IOperation operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            if (stripped is IAwaitOperation awaited)
            {
                stripped = ValidityTests.StripConversions(awaited.Operation);
            }

            // The Read and ReadAsync members of System.IO.Stream and System.IO.TextReader (and of types derived from them).
            return stripped is IInvocationOperation { TargetMethod: { Name: "Read" or "ReadAsync", ContainingType: { } owner } } read
                && IsStreamOrTextReader(read, owner);
        }

        private static bool IsStreamOrTextReader(IOperation context, ITypeSymbol owner)
        {
            for (var current = owner; current is not null; current = current.BaseType)
            {
                if (WellKnown.IsSdkType(context, current, "System.IO.Stream") || WellKnown.IsSdkType(context, current, "System.IO.TextReader"))
                {
                    return true;
                }
            }

            return false;
        }

        private static bool IsFloatingPointType(IOperation context, ITypeSymbol? type) =>
            type is not null
            && (type.SpecialType is SpecialType.System_Single or SpecialType.System_Double
                || WellKnown.IsSdkType(context, type, "System.Half"));

        private static bool IsExactNumericEqualityCondition(IOperation condition) =>
            ValidityTests.StripConversions(condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq
            && ValidityTests.IsNumeric(eq.LeftOperand.Type)
            && ValidityTests.IsNumeric(eq.RightOperand.Type);

        private static bool IsZeroConditionalClamp(IOperation operation)
        {
            if (operation is not IConditionalOperation { Syntax: ConditionalExpressionSyntax } conditional
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation comparison)
            {
                return false;
            }

            var left = ValidityTests.StripConversions(comparison.LeftOperand);
            var right = ValidityTests.StripConversions(comparison.RightOperand);
            var constant = left is { ConstantValue.HasValue: true } ? left : right;
            return constant is { ConstantValue.HasValue: true } && ConstantReads.CompareNumbers(constant.ConstantValue.Value, 0) == 0;
        }

        private bool IsGeneratorCompletionYieldBreak(IOperation operation, bool firesWhenConditionFalse)
        {
            if (_body is null || operation is not IConditionalOperation conditional || EnclosingLoopOfBreak(conditional) is null)
            {
                return false;
            }

            var branch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            return LastReturnOperation(branch) is { Kind: OperationKind.YieldBreak }
                && _body.DescendantsAndSelf().OfType<IReturnOperation>().Any(ret => ret.Kind == OperationKind.YieldReturn);
        }

        private static IReturnOperation? LastReturnOperation(IOperation? branch) => branch switch
        {
            IBlockOperation block => block.Operations.IsEmpty ? null : LastReturnOperation(block.Operations[block.Operations.Length - 1]),
            IReturnOperation ret => ret,
            _ => null,
        };

        // UGG override: UGG4003
        // Why: IsIdempotentRelaxationShape sets matchedConditional exactly when it returns true (`if (holds) { matchedConditional = conditional; } return holds;`), and the `&&` reaches the `!` only after a true.
        private static bool IsExactIdempotentRelaxationContinue(IOperation operation, bool firesWhenConditionFalse) =>
            IsIdempotentRelaxationShape(operation, firesWhenConditionFalse, out var conditional)
            && !HasAdditionalBypassedStatements(RegionOf(conditional!));

        // UGG override: UGG4003
        // Why: IsIdempotentRelaxationShape sets matchedConditional exactly when it returns true (`if (holds) { matchedConditional = conditional; } return holds;`), and the `&&` reaches the `!` only after a true.
        private static bool IsPartialIdempotentRelaxationContinue(IOperation operation, bool firesWhenConditionFalse) =>
            IsIdempotentRelaxationShape(operation, firesWhenConditionFalse, out var conditional)
            && HasAdditionalBypassedStatements(RegionOf(conditional!));

        // UGG override: UGG7001
        // Why: the source of the 1 is the meaning of "additional": a bypassed statement beyond the first, so the question is "more than one"; the count is of this region's statements, and no symbol or API gives it.
        private static bool HasAdditionalBypassedStatements(System.Collections.Generic.List<IOperation> region) =>
            region.Count > 1;

        private static bool IsIdempotentRelaxationShape(IOperation operation, bool firesWhenConditionFalse, out IConditionalOperation? matchedConditional)
        {
            matchedConditional = null;
            if (firesWhenConditionFalse || operation is not IConditionalOperation { WhenFalse: null } conditional)
            {
                return false;
            }

            if (LastBranchOperation(conditional.WhenTrue) is not { BranchKind: BranchKind.Continue }
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual,
                } cmp)
            {
                return false;
            }

            var holds = StatementsAfter(conditional).FirstOrDefault() is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation nextAssign }
                && ((SameExpression(cmp.LeftOperand, nextAssign.Value) && SameExpression(cmp.RightOperand, nextAssign.Target))
                    || (SameExpression(cmp.RightOperand, nextAssign.Value) && SameExpression(cmp.LeftOperand, nextAssign.Target)));
            if (holds)
            {
                matchedConditional = conditional;
            }

            return holds;
        }

        private bool IsUnprovenSkipCondition(IOperation operation, bool firesWhenConditionFalse)
        {
            if (operation is not IConditionalOperation conditional)
            {
                return false;
            }

            var exitingBranch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            var exit = SkipExitOf(exitingBranch);
            if (exit == SkipExit.Continue && BranchMutatesForLoopCounter(exitingBranch))
            {
                return false;
            }

            if (HasBitmaskShiftTest(conditional.Condition))
            {
                return true;
            }

            if (ConditionHasNonZeroNumericLiteral(conditional.Condition))
            {
                return false;
            }

            var unknownSide = ValidityTests.FailingSide(conditional.Condition) == FailSide.Unknown;
            return (exit == SkipExit.Continue && (TestsEnumDiscriminator(conditional.Condition) || ComparesForLoopCounterWithVariable(conditional.Condition)))
                || (unknownSide && _containing is IMethodSymbol { ReturnsVoid: false } && exit is SkipExit.Continue or SkipExit.Break)
                || (unknownSide && EnclosingLoopOfBreak(conditional) is null && exit == SkipExit.Return && HasPriorWriteToBufferParameter(conditional));
        }

        private bool IsCheckedLoss(GuardKind kind, IOperation operation, bool firesWhenConditionFalse) =>
            (kind == GuardKind.Skip && IsFilteredOwnConstantsSkip(operation, firesWhenConditionFalse))
            || (kind == GuardKind.Skip && operation is ISwitchOperation enumSwitch && IsEnumSwitchWithoutDefault(enumSwitch))
            || (kind == GuardKind.Skip && operation is ISwitchExpressionArmOperation)
            || (kind == GuardKind.Skip && IsStructuredOrCollectionCapSkip(operation, firesWhenConditionFalse))
            || (kind == GuardKind.Skip && operation is IConditionalOperation zeroSkip && ProvenLoss.ZeroSizeCallSkipsWork(zeroSkip, firesWhenConditionFalse, CalleeBodyOf, ConstantBoolOf))
            || (kind == GuardKind.Skip && operation is IConditionalOperation provenSkip && IsProvenSilentSkip(provenSkip, firesWhenConditionFalse))
            || (kind == GuardKind.Replace && IsHardcodedDefaultCoalesce(operation) && operation is ICoalesceOperation coalesce && CoalesceLeftRootIsParameter(coalesce))
            || (kind == GuardKind.Replace && operation is IConditionalOperation { Syntax: IfStatementSyntax } flagCond && FlagReplacementOf(flagCond) is not null && !ContainingTypeHasPairwiseInequalityRefusal())
            || (kind == GuardKind.Replace && operation is IConditionalOperation { Syntax: ConditionalExpressionSyntax } lookupTernary && ConditionHasDictionaryLookup(lookupTernary.Condition) && LookupFallbackArm(lookupTernary, ValidityTests.StripConversions(lookupTernary.WhenTrue), ValidityTests.StripConversions(lookupTernary.WhenFalse), out _) is { } lookupFallback && !ConstantReads.IsZero(lookupFallback) && !IsStaticEmptyCollectionFallback(lookupFallback))
            || (kind == GuardKind.Replace && operation is ICatchClauseOperation catchReplace && IsConstructedFallbackCatchReplace(catchReplace))
            || (kind == GuardKind.Replace && operation is IConditionalOperation { Syntax: IfStatementSyntax } replaceIf && IsProvenIfReplace(replaceIf, firesWhenConditionFalse))
            || (kind == GuardKind.Swallow && operation is ICatchClauseOperation clause && (ProvenLoss.HandlerOnlyLeaves(clause) || IsUntracedStoredReasonCatchSwallow(clause) || IsReachableParameterOverflowSwallow(clause)))
            || (kind == GuardKind.Clamp && operation is IInvocationOperation clampCall && (ProvenLoss.IsDataClampAgainstLiteral(clampCall) || ProvenLoss.IsClampInsideAcceptedRange(clampCall, _body) || ProvenLoss.IsUnconstrainedParameterClamp(clampCall, _body, _containing is IMethodSymbol m && !CallerProcessing.IsReachableOnlyFromTheAnalysedCode(_model.Compilation, m)) || ProvenLoss.IsPositiveFloorOnQuotient(clampCall) || ProvenLoss.IsUnboundedLengthClamp(clampCall, _model.Compilation)))
            || (kind == GuardKind.Clamp && operation is IConditionalOperation saturating && ProvenLoss.IsSaturatingNarrowing(saturating))
            || (kind == GuardKind.Replace && operation is ISwitchExpressionOperation dispatch && IsHardcodedDefaultArm(dispatch))
            || (kind == GuardKind.Replace && operation is ISwitchOperation switchStmt && IsHardcodedDefaultSection(switchStmt))
            || (kind is GuardKind.Reject or GuardKind.Replace
                && operation is IConditionalOperation failureCond
                && ValidityTests.FailingSide(failureCond.Condition) == FailSide.WhenTrue
                && DefiniteNarrowingRules.IsIndistinguishableFailureReturn(kind, failureCond, firesWhenConditionFalse, failureCond.Syntax is IfStatementSyntax ? BypassedRegionOf(failureCond) : null, _containing));

        private void TryRecordFixedFieldBoolSwitchArmSkip(ISwitchExpressionOperation switchExpression)
        {
            if (switchExpression.Type?.SpecialType != SpecialType.System_Boolean
                || !switchExpression.Arms.Any(arm => ValidityTests.StripConversions(arm.Value) is { ConstantValue: { HasValue: true, Value: bool } })
                || (_body is not null && YesNoAnswer.IsReturnedSwitch(_model.Compilation, _containing, switchExpression, _body)))
            {
                return;
            }

            foreach (var arm in switchExpression.Arms)
            {
                if (CoversAll(arm.Pattern) || arm.Syntax is not SwitchExpressionArmSyntax syntax)
                {
                    continue;
                }

                var stripped = ValidityTests.StripConversions(arm.Value);
                if (stripped is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var inner })
                {
                    stripped = ValidityTests.StripConversions(inner);
                }

                var isFixedBoolMember = (stripped is IFieldReferenceOperation { Field: { Type.SpecialType: SpecialType.System_Boolean, IsConst: false } f } && (FixedMembers.IsFixed(_model.Compilation, f) || IsUnwrittenInternalBoolMember(f)))
                    || (stripped is IPropertyReferenceOperation { Property: { Type.SpecialType: SpecialType.System_Boolean, IsIndexer: false } p } && (FixedMembers.IsFixed(_model.Compilation, p) || IsUnwrittenInternalBoolMember(p)));
                if (isFixedBoolMember)
                {
                    var text = "switch (" + (switchExpression.Syntax as SwitchExpressionSyntax)?.GoverningExpression + ") " + syntax.Pattern;
                    AddGuard(
                        syntax,
                        arm,
                        syntax.GetLocation(),
                        text,
                        GuardKind.Skip,
                        ImmutableArray<IOperation>.Empty,
                        firesWhenConditionFalse: false,
                        exceptionType: null,
                        new SiteColumns("unknown", "none", "none"),
                        narrowingOnly: true);
                }
            }
        }

        private bool IsStructuredOrCollectionCapSkip(IOperation operation, bool firesWhenConditionFalse)
        {
            if (firesWhenConditionFalse || operation is not IConditionalOperation { Syntax: IfStatementSyntax, WhenFalse: null } conditional)
            {
                return false;
            }

            if (IsBareReturnFalse(conditional.WhenTrue)
                && _containing is IMethodSymbol { ReturnsVoid: false, IsAsync: false } method
                && method.ReturnType.SpecialType == SpecialType.System_Boolean
                && !IsEqualityMethod(_model.Compilation, method)
                && !method.Parameters.Any(p => p.RefKind is RefKind.Out or RefKind.Ref)
                && EnclosingLoopOfBreak(conditional) is null
                && !(_body is not null && _body.DescendantsAndSelf().Any(n => !IsInsideNestedFunction(n, _body) && n is ILoopOperation))
                && ConditionComparesStructuredMember(conditional.Condition))
            {
                return true;
            }

            return !ReadsParameterOrDestroyedField(conditional.Condition)
                && ConditionReadsFieldCollectionCount(conditional.Condition, out var collectionField)
                && collectionField is not null
                && BypassedRegionMutatesFieldWithInput(conditional, collectionField);
        }

        private static bool IsConstructedFallbackCatchReplace(ICatchClauseOperation clause) =>
            FindReturn(clause.Handler)?.ReturnedValue is { } returned
            && ValidityTests.StripConversions(returned) is IObjectCreationOperation;

        private static bool IsUntracedStoredReasonCatchSwallow(ICatchClauseOperation clause) =>
            clause.Handler.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Any(assign =>
                assign.Target.Type?.SpecialType == SpecialType.System_String);

        private bool IsReachableParameterOverflowSwallow(ICatchClauseOperation clause) =>
            clause.ExceptionType is not null
            && WellKnown.IsSdkType(_model.Compilation, clause.ExceptionType, "System.OverflowException")
            && _containing is IMethodSymbol method
            && !CallerProcessing.IsReachableOnlyFromTheAnalysedCode(_model.Compilation, method)
            && clause.Parent is ITryOperation tryOp
            && !tryOp.Body.DescendantsAndSelf().Any(op => op.Syntax is PrefixUnaryExpressionSyntax { OperatorToken.RawKind: (int)SyntaxKind.AsteriskToken } or MemberAccessExpressionSyntax { OperatorToken.RawKind: (int)SyntaxKind.MinusGreaterThanToken })
            && tryOp.Body.DescendantsAndSelf().Any(op =>
                (op is IBinaryOperation { IsChecked: true } or IConversionOperation { IsChecked: true })
                && op.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any());

        private bool IsEnumSwitchWithoutDefault(ISwitchOperation switchStatement) =>
            switchStatement.Value.Type is { TypeKind: TypeKind.Enum } enumType
            && !enumType.DeclarationsIn(_model.Compilation).IsEmpty
            && !switchStatement.Cases.Any(section => section.Clauses.Any(clause => clause is IDefaultCaseClauseOperation));

        private bool IsUnwrittenInternalBoolMember(ISymbol member)
        {
            if (member.ContainingType is not { } owner
                || !SymbolEqualityComparer.Default.Equals(owner.ContainingAssembly, _model.Compilation.Assembly)
                || !IsSealedOffFromOutsideAssemblies(owner))
            {
                return false;
            }

            var written = WrittenOriginalSymbolsCache.GetValue(
                _model.Compilation,
                comp => new Lazy<System.Collections.Generic.HashSet<ISymbol>>(() =>
                {
                    var perTree = ProgramIndex.InParallel(
                        comp.SyntaxTrees.ToArray(),
                        tree => UnnecessaryGuardGuard.Analysis.CompilationModels.Of(comp, tree).GetOperation(tree.GetRoot()) is { } root ? StateWrites.Of(root, null) : new System.Collections.Generic.List<StateWrite>());
                    return new System.Collections.Generic.HashSet<ISymbol>(perTree.SelectMany(writes => writes).Select(w => w.Symbol.OriginalDefinition), SymbolEqualityComparer.Default);
                })).Value;

            return !written.Contains(member.OriginalDefinition);
        }

        private bool IsSealedOffFromOutsideAssemblies(INamedTypeSymbol type)
        {
            var internalsShared = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "System.Runtime.CompilerServices.InternalsVisibleToAttribute") is { } shared
                && _model.Compilation.Assembly.GetAttributes().Any(attribute => SymbolEqualityComparer.Default.Equals(attribute.AttributeClass, shared));
            for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
            {
                switch (current.DeclaredAccessibility)
                {
                    case Accessibility.Private or Accessibility.ProtectedAndInternal:
                        return true;
                    case Accessibility.Internal:
                        return !internalsShared;
                    default:
                        break;
                }
            }

            return false;
        }

        private bool IsProvenIfReplace(IConditionalOperation conditional, bool firesWhenConditionFalse)
        {
            if (!firesWhenConditionFalse && conditional.WhenFalse is null && ExitOf(conditional.WhenTrue) is null)
            {
                var writes = conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().ToList();
                return writes.Any(w => w.Target.Type?.TypeKind == TypeKind.Enum && ValidityTests.StripConversions(w.Value) is { ConstantValue.HasValue: true })
                    && writes.Any(w => w.Target.Type?.SpecialType == SpecialType.System_String);
            }

            if (!firesWhenConditionFalse
                && conditional.WhenFalse is null
                && _containing is IMethodSymbol { ReturnType: { TypeKind: TypeKind.Enum } retEnum }
                && !retEnum.DeclarationsIn(_model.Compilation).IsEmpty
                && FindReturn(conditional.WhenTrue)?.ReturnedValue is { } retVal
                && ValidityTests.StripConversions(retVal) is { ConstantValue.HasValue: true }
                && ValidityTests.StripConversions(conditional.Condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr }
                && conditional.Condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(c =>
                    UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(c.TargetMethod.ContainingType, "System.Linq.Enumerable")
                    && string.Equals(c.TargetMethod.Name, "Any", StringComparison.Ordinal)))
            {
                return true;
            }

            return false;
        }

        private bool IsDropUnprovenForWarning(
            IConditionalOperation conditional,
            ExitInfo dropExit,
            IOperation dropBranch,
            System.Collections.Generic.List<IOperation> region,
            ImmutableArray<LoopContext> loops)
        {
            var divertsWhenFalse = !ReferenceEquals(dropBranch, conditional.WhenTrue);
            if (dropExit.Kind != GuardKind.Skip
                || region.Count == 0
                || !RegionReferencesAnyStateOrInput(region)
                || !loops.Any(loop => loop.IsForEach || (ReturnOf(dropBranch) is not null && GoesThroughByIndex(conditional.Condition, loop)))
                || IsGeneratorCompletionYieldBreak(conditional, divertsWhenFalse)
                || IsPartialIdempotentRelaxationContinue(conditional, divertsWhenFalse)
                || IsAccumulatorOrMultiWriteLoopBreak(conditional, divertsWhenFalse, loops)
                || LastBranchOperation(dropBranch) is { BranchKind: BranchKind.Break }
                || ConditionHasDictionaryLookup(conditional.Condition)
                || ConditionHasSetContains(conditional.Condition)
                || ConditionHasAsyncAwait(conditional.Condition)
                || ConditionHasSymbolIdentityEquality(conditional.Condition)
                || ConditionHasFloatingPointArithmeticComparison(conditional.Condition)
                || ConditionIsGuardedByBoolParameterBeforeRemove(conditional, region)
                || RegionEndsWithUnconditionalReturn(region)
                || EnclosingDescendantsLoopVisitsChildren(conditional)
                || RegionIsPureValidator(region)
                || IsPureBooleanExistenceScanLoop(conditional.Condition, region)
                || (!ConditionCallsOpaqueNonSdkMethod(conditional.Condition) && BypassedOnlyBuildsLocalResult(region, isDrop: true))
                || (LastBranchOperation(dropBranch) is { BranchKind: BranchKind.Continue } && IsInternalNonStubHelperOrSinkBypass(conditional.Condition, region)))
            {
                return true;
            }

            if (OtherCodeHandles.Find(_model.Compilation, conditional, dropBranch, region) != HandledBy.None
                || OtherRouteToTheElement.Find(_model.Compilation, conditional, region) != OtherRoute.None
                || TracedExit.Find(_model.Compilation, conditional, dropBranch, region) != TracedBy.None)
            {
                return true;
            }

            return LastBranchOperation(dropBranch) is { BranchKind: BranchKind.Continue }
                && SkippedElementFate.Of(_model.Compilation, conditional, dropBranch, region) != ElementFate.Lost;
        }

        private bool IsProvenSilentSkip(IConditionalOperation conditional, bool firesWhenConditionFalse)
        {
            if (conditional.Syntax is not IfStatementSyntax)
            {
                return false;
            }

            if (LeavesBy(conditional, firesWhenConditionFalse, out var exitingBranch) is not ((SkipExit.Return or SkipExit.Continue) and SkipExit skipExit))
            {
                return false;
            }

            var region = BypassedRegionOf(conditional);
            if (IsSilentSkipExcludedByShape(conditional, firesWhenConditionFalse, exitingBranch, region, skipExit))
            {
                return false;
            }

            if (OtherRouteToTheElement.Find(_model.Compilation, conditional, region) != OtherRoute.None
                || TracedExit.Find(_model.Compilation, conditional, exitingBranch ?? conditional.Condition, region) != TracedBy.None)
            {
                return false;
            }

            foreach (var handled in OtherCodeHandles.All(_model.Compilation, conditional, exitingBranch ?? conditional.Condition, region))
            {
                if (handled == HandledBy.BranchOwnWork && (exitingBranch is null || IsIncompleteOrResetBranchWork(exitingBranch, region, skipExit)))
                {
                    continue;
                }

                return false;
            }

            return !(skipExit == SkipExit.Continue
                && exitingBranch is not null
                && SkippedElementFate.Of(_model.Compilation, conditional, exitingBranch, region) != ElementFate.Lost
                && !IsIncompleteOrResetBranchWork(exitingBranch, region, skipExit));
        }

        private bool IsSilentSkipExcludedByShape(
            IConditionalOperation conditional,
            bool firesWhenConditionFalse,
            IOperation? exitingBranch,
            System.Collections.Generic.List<IOperation> region,
            SkipExit skipExit)
        {
            if (region.Count == 0
                || !RegionReferencesAnyStateOrInput(region)
                || (exitingBranch is not null && IsIteratorYieldBreak(exitingBranch))
                || IsConstantOutParameterReturn(conditional, firesWhenConditionFalse)
                || ConditionHasDictionaryLookup(conditional.Condition)
                || ConditionReadsAnalyzerConfigOptions(conditional.Condition)
                || ConditionHasConcurrencyPrimitive(conditional.Condition)
                || ConditionIsEnumeratorMoveNext(conditional.Condition)
                || ConditionHasFloatingPointArithmeticComparison(conditional.Condition)
                || ConditionIsGuardedByBoolParameterBeforeRemove(conditional, region)
                || IsTypeArgumentsEmptyGuard(conditional, firesWhenConditionFalse, region)
                || IsExclusionTwoNullMeansAbsent(conditional, firesWhenConditionFalse)
                || IsPointerLoopNullStop(conditional)
                || IsNegativeIndexGuardForBypassedRead(conditional, firesWhenConditionFalse, region)
                || (skipExit == SkipExit.Continue && IsBitwiseOrZeroFastPathContinue(conditional, firesWhenConditionFalse, region))
                || (skipExit == SkipExit.Continue && IsBooleanScanLoopFlagContinue(conditional, firesWhenConditionFalse))
                || (skipExit == SkipExit.Continue && exitingBranch is not null && ExitingBranchWritesReturnedLocal(exitingBranch, region))
                || (skipExit == SkipExit.Return && exitingBranch is not null && IsPureBooleanWalkerPredicateVisit(exitingBranch, region))
                || RegionIsPureValidator(region)
                || IsInternalNonStubHelperOrSinkBypass(conditional.Condition, region))
            {
                return true;
            }

            if (skipExit == SkipExit.Return)
            {
                return (!RegionCallsContainingMethod(region) && IsUnprovenBoundaryOfTheSkippedWork(conditional.Condition, region))
                    || ConditionIsCallerBoolParameterSwitch(conditional.Condition)
                    || IsEmptyOrZeroGuardForLoopOnlyRegion(conditional, firesWhenConditionFalse, region)
                    || (!firesWhenConditionFalse
                        && !ConditionHasZeroOrLiteralLengthOrFloatValidity(conditional.Condition)
                        && _containing is IMethodSymbol retMethod
                        && ((retMethod.ReturnsVoid && retMethod.Parameters.Any(IsOutputOnlyParameter))
                            || (!retMethod.ReturnsVoid && retMethod.ReturnType.SpecialType != SpecialType.System_Boolean))
                        && BypassedOnlyBuildsLocalResult(region, isDrop: false)
                        && !region.Any(statement => HandsInputOn(statement, conditional.Condition)));
            }

                if ((exitingBranch is null || !IsIncompleteOrResetBranchWork(exitingBranch, region, skipExit))
                    && (RegionEndsWithUnconditionalReturn(region)
                        || IsPureBooleanExistenceScanLoop(conditional.Condition, region)
                        || (!firesWhenConditionFalse && !ConditionHasZeroOrLiteralLengthOrFloatValidity(conditional.Condition) && BypassedOnlyBuildsLocalResult(region, isDrop: false))))
                {
                    return true;
                }

                return false;
        }

        private bool ExitingBranchWritesReturnedLocal(IOperation exitingBranch, System.Collections.Generic.List<IOperation> region)
        {
            if (_body is not { } body || _containing is not IMethodSymbol { ReturnsVoid: false })
            {
                return false;
            }

            var preExit = PreExitStatements(exitingBranch);
            return !preExit.IsEmpty
                && preExit.Any(statement =>
                    statement is IExpressionStatementOperation { Operation: var expr }
                    && SiteColumnRules.CountedTarget(expr) is ILocalReferenceOperation { Local: var local }
                    && !OnlyCountsThePassedOver(expr, local, region)
                    && body.DescendantsAndSelf().OfType<IReturnOperation>().Any(returned =>
                        returned.ReturnedValue is { } value
                        && value.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(read =>
                            SymbolEqualityComparer.Default.Equals(read.Local, local))));
        }

        // A step by a constant into a local the bypassed code never writes counts how often something was passed over. It adds nothing of
        // what was passed over to the result, and a count that is only returned is no record.
        private bool OnlyCountsThePassedOver(IOperation count, ILocalSymbol local, System.Collections.Generic.List<IOperation> region) =>
            IsStepByConstant(count)
            && !region.Any(statement => statement.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(target => target is ILocalReferenceOperation written && SymbolEqualityComparer.Default.Equals(written.Local, local))))
            && !RecordedCounter.Holds(_model.Compilation, count, local);

        private static bool IsStepByConstant(IOperation count) => count switch
        {
            IIncrementOrDecrementOperation => true,
            ICompoundAssignmentOperation compound => compound.Value.ConstantValue.HasValue,
            ISimpleAssignmentOperation assignment => ValidityTests.StripConversions(assignment.Value) is IBinaryOperation sum
                && (sum.LeftOperand.ConstantValue.HasValue || sum.RightOperand.ConstantValue.HasValue),
            _ => false,
        };

        private static bool RegionReferencesAnyStateOrInput(System.Collections.Generic.List<IOperation> region) =>
            region.Any(static stmt => stmt.DescendantsAndSelf().Any(static n =>
                n is IParameterReferenceOperation or ILocalReferenceOperation or IFieldReferenceOperation or IPropertyReferenceOperation or IInstanceReferenceOperation));

        private bool IsIncompleteOrResetBranchWork(IOperation exitingBranch, System.Collections.Generic.List<IOperation> region, SkipExit exit)
        {
            var preExit = PreExitStatements(exitingBranch);
            if (preExit.IsEmpty)
            {
                return false;
            }

            if (exit == SkipExit.Return)
            {
                if (!exitingBranch.DescendantsAndSelf().Any(node => node is IInvocationOperation or IObjectCreationOperation)
                    && preExit.All(IsNullDefaultOrEmptyFieldOrPropertyReset))
                {
                    return true;
                }

                // Incomplete fast-path store: branch writes a dictionary/field entry directly and returns, while the bypassed region runs a reporting guard or mutating call before writing that same container.
                var branchContainers = new System.Collections.Generic.HashSet<ISymbol>(
                    preExit.SelectMany(s => StateWrites.Of(s, null)).Select(w => w.Symbol),
                    SymbolEqualityComparer.Default);
                var lastRegionStmt = region.LastOrDefault();
                if (HasSingleElement(preExit)
                    && HasMultipleElements(region)
                    && preExit.All(s => s is IExpressionStatementOperation)
                    && branchContainers.Count > 0
                    && lastRegionStmt is not null
                    && StateWrites.Of(lastRegionStmt, null).Any(w => branchContainers.Contains(w.Symbol))
                    && region.Any(s => !ReferenceEquals(s, lastRegionStmt) && s is IConditionalOperation or IExpressionStatementOperation { Operation: IInvocationOperation }))
                {
                    return true;
                }

                return false;
            }

            if (exit == SkipExit.Continue && !exitingBranch.DescendantsAndSelf().Any(node => node is IInvocationOperation or IObjectCreationOperation))
            {
                // Partial parallel-array fill before continue: branch writes array element(s) `a[idx] = ...`, while the bypassed body writes additional distinct array(s) at elements.
                var branchArrays = new System.Collections.Generic.HashSet<ISymbol>(
                    preExit.SelectMany(s => s.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
                        .Select(a => a.Target is IArrayElementReferenceOperation arr ? ReferencedSymbol(arr.ArrayReference) : null)
                        .OfType<ISymbol>(),
                    SymbolEqualityComparer.Default);
                if (branchArrays.Count > 0)
                {
                    var regionArrays = new System.Collections.Generic.HashSet<ISymbol>(
                        region.SelectMany(s => s.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>())
                            .Select(a => a.Target is IArrayElementReferenceOperation arr ? ReferencedSymbol(arr.ArrayReference) : null)
                            .OfType<ISymbol>(),
                        SymbolEqualityComparer.Default);
                    return regionArrays.Except(branchArrays, SymbolEqualityComparer.Default).Any();
                }
            }

            return false;
        }

        private bool IsNullDefaultOrEmptyFieldOrPropertyReset(IOperation statement)
        {
            if (statement is not IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assign }
                || ValidityTests.StripConversions(assign.Target) is not (IFieldReferenceOperation or IPropertyReferenceOperation))
            {
                return false;
            }

            if (IsZeroNullOrDefaultReset(assign.Value))
            {
                return true;
            }

            return (ValidityTests.StripConversions(assign.Value) is IPropertyReferenceOperation { Property: { IsStatic: true, Name: "Empty" } emptyProp }
                    && (UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, emptyProp)
                        || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(emptyProp.ContainingType, "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableDictionary`2")))
                || (ValidityTests.StripConversions(assign.Value) is IFieldReferenceOperation { Field: { IsStatic: true, Name: "Empty" } emptyField }
                    && (UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, emptyField)
                        || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(emptyField.ContainingType, "System.Collections.Immutable.ImmutableHashSet`1", "System.Collections.Immutable.ImmutableArray`1", "System.Collections.Immutable.ImmutableList`1", "System.Collections.Immutable.ImmutableDictionary`2")));
        }

        private bool ConditionHasSetContains(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, call.TargetMethod)
                && string.Equals(call.TargetMethod.Name, "Contains", StringComparison.Ordinal)
                && call.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                && call.Instance is not null
                && call.Instance.Type?.SpecialType != SpecialType.System_String);

        private static bool ConditionHasAsyncAwait(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IAwaitOperation>().Any();

        private bool ConditionHasSymbolIdentityEquality(IOperation condition) =>
            UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.SymbolEqualityComparer") is { } secType
            && condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, secType));

        private bool ConditionHasConcurrencyPrimitive(IOperation condition)
        {
            var interlocked = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "System.Threading.Interlocked");
            var volatileType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "System.Threading.Volatile");
            if (interlocked is null && volatileType is null)
            {
                return false;
            }

            foreach (var node in condition.DescendantsAndSelf())
            {
                if (node is IInvocationOperation call
                    && ((interlocked is not null && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, interlocked))
                        || (volatileType is not null && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, volatileType))))
                {
                    return true;
                }

                if (node is ILocalReferenceOperation { Local: var local }
                    && WritesOf(local).Any(w => w.Value.DescendantsAndSelf().OfType<IInvocationOperation>().Any(c =>
                        (interlocked is not null && SymbolEqualityComparer.Default.Equals(c.TargetMethod.ContainingType?.OriginalDefinition, interlocked))
                        || (volatileType is not null && SymbolEqualityComparer.Default.Equals(c.TargetMethod.ContainingType?.OriginalDefinition, volatileType)))))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ConditionIsEnumeratorMoveNext(IOperation condition)
        {
            var stripped = ValidityTests.StripConversions(condition);
            if (stripped is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var inner })
            {
                stripped = ValidityTests.StripConversions(inner);
            }

            if (stripped is not IInvocationOperation call
                || !call.Arguments.IsEmpty
                || call.TargetMethod.ReturnType.SpecialType != SpecialType.System_Boolean
                || _model.Compilation.GetSpecialType(SpecialType.System_Collections_IEnumerator) is not { } enumeratorType)
            {
                return false;
            }

            var moveNext = enumeratorType.GetMembers("MoveNext").OfType<IMethodSymbol>().FirstOrDefault();
            if (moveNext is null)
            {
                return false;
            }

            return SymbolEqualityComparer.Default.Equals(call.TargetMethod.OriginalDefinition, moveNext)
                || (call.TargetMethod.ContainingType?.AllInterfaces.Any(iface => SymbolEqualityComparer.Default.Equals(iface, enumeratorType)) == true
                    && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType.FindImplementationForInterfaceMember(moveNext), call.TargetMethod));
        }

        private static bool ConditionIsCallerBoolParameterSwitch(IOperation condition)
        {
            var stripped = ValidityTests.StripConversions(condition);
            if (stripped is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var inner })
            {
                stripped = ValidityTests.StripConversions(inner);
            }

            return stripped is IParameterReferenceOperation { Parameter: { RefKind: RefKind.None, Type.SpecialType: SpecialType.System_Boolean } };
        }

        private static bool IsNegativeIndexGuardForBypassedRead(IConditionalOperation conditional, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (firesWhenConditionFalse
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan } lt
                || ValidityTests.StripConversions(lt.RightOperand) is not { ConstantValue: { HasValue: true, Value: var zero } }
                || ConstantReads.CompareNumbers(zero, 0) != 0
                || ValidityTests.StripConversions(lt.LeftOperand) is not ILocalReferenceOperation { Local: var idx })
            {
                return false;
            }

            return region.Any(stmt => stmt.DescendantsAndSelf().Any(node =>
                (node is IArrayElementReferenceOperation arr && arr.Indices.Any(i => ReferencesLocal(i, idx)))
                || (node is IPropertyReferenceOperation { Property.IsIndexer: true } indexer && indexer.Arguments.Any(a => ReferencesLocal(a.Value, idx)))));
        }

        private static bool ReferencesLocal(IOperation operation, ILocalSymbol local) =>
            operation.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(r => SymbolEqualityComparer.Default.Equals(r.Local, local));

        private bool IsEmptyOrZeroGuardForLoopOnlyRegion(IConditionalOperation conditional, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (firesWhenConditionFalse
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr })
            {
                return false;
            }

            var arms = SplitOrArms(conditional.Condition);
            if (!arms.All(IsNullOrZeroCheck)
                || !arms.Any(arm => arm.DescendantsAndSelf().Any(IsSizePropertyRead) || IsZeroNumericSymbolUsedInRegion(arm, region)))
            {
                return false;
            }

            return region.Any(s => s is ILoopOperation)
                && region.All(s => s is ILoopOperation or IVariableDeclarationGroupOperation);
        }

        private static bool IsZeroNumericSymbolUsedInRegion(IOperation arm, System.Collections.Generic.List<IOperation> region)
        {
            if (ValidityTests.StripConversions(arm) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual } bin)
            {
                return false;
            }

            IOperation? other = null;
            if (ConstantReads.IsZero(bin.LeftOperand))
            {
                other = bin.RightOperand;
            }
            else if (ConstantReads.IsZero(bin.RightOperand))
            {
                other = bin.LeftOperand;
            }

            if (other is null)
            {
                return false;
            }

            var symbols = StateWrites.Referenced(other).ToList();
            return symbols.Count > 0 && region.Any(stmt => StateWrites.Referenced(stmt).Any(s => symbols.Contains(s, SymbolEqualityComparer.Default)));
        }

        private static bool IsBooleanScanLoopFlagContinue(IConditionalOperation conditional, bool firesWhenConditionFalse)
        {
            if (firesWhenConditionFalse || conditional.Parent is not IBlockOperation parentBlock)
            {
                return false;
            }

            var cond = ValidityTests.StripConversions(conditional.Condition);
            if (cond is IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var inner })
            {
                cond = ValidityTests.StripConversions(inner);
            }

            if (cond is not ILocalReferenceOperation { Local: { Type.SpecialType: SpecialType.System_Boolean } flag })
            {
                return false;
            }

            ILoopOperation? scanLoop = null;
            bool sawDeclBeforePrevious = false;
            IOperation? previous = null;
            foreach (var op in parentBlock.Operations)
            {
                if (ReferenceEquals(op, conditional))
                {
                    scanLoop = previous as ILoopOperation;
                    break;
                }

                if (previous is IVariableDeclarationGroupOperation declGroup
                    && declGroup.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().Any(d =>
                        SymbolEqualityComparer.Default.Equals(d.Symbol, flag)
                        && d.Initializer?.Value.ConstantValue is { HasValue: true, Value: bool }))
                {
                    sawDeclBeforePrevious = true;
                }

                previous = op;
            }

            if (scanLoop is null || !sawDeclBeforePrevious)
            {
                return false;
            }

            return !StateWrites.Of(scanLoop.Body, null).Any(w =>
                !SymbolEqualityComparer.Default.Equals(w.Symbol, flag)
                && !(w.Symbol is ILocalSymbol l && l.DeclaringSyntaxReferences.Any(r => scanLoop.Syntax.Span.Contains(r.Span))));
        }

        private bool IsPureBooleanWalkerPredicateVisit(IOperation exitingBranch, System.Collections.Generic.List<IOperation> region)
        {
            if (_containing is not IMethodSymbol { IsOverride: true, ReturnsVoid: true } method)
            {
                return false;
            }

            var walkerType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.Operations.OperationWalker");
            var visitorType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.Operations.OperationVisitor");
            bool IsBaseDispatch(IMethodSymbol m) =>
                (walkerType is not null && SymbolEqualityComparer.Default.Equals(m.ContainingType?.OriginalDefinition, walkerType))
                || (visitorType is not null && SymbolEqualityComparer.Default.Equals(m.ContainingType?.OriginalDefinition, visitorType));

            if (!exitingBranch.DescendantsAndSelf().OfType<IInvocationOperation>().Any(c => IsBaseDispatch(c.TargetMethod)))
            {
                return false;
            }

            var writes = region.SelectMany(r => StateWrites.Of(r, null)).ToList();
            if (writes.Count == 0
                || !writes.All(w => (w.Symbol is IFieldSymbol { Type.SpecialType: SpecialType.System_Boolean } f && SymbolEqualityComparer.Default.Equals(f.ContainingType?.OriginalDefinition, method.ContainingType?.OriginalDefinition))
                    || (w.Symbol is IPropertySymbol { Type.SpecialType: SpecialType.System_Boolean } p && SymbolEqualityComparer.Default.Equals(p.ContainingType?.OriginalDefinition, method.ContainingType?.OriginalDefinition))))
            {
                return false;
            }

            return region.SelectMany(r => r.DescendantsAndSelf().OfType<IInvocationOperation>()).All(c =>
                IsBaseDispatch(c.TargetMethod)
                || !StateWrites.ChangesItsReceiver(c));
        }

        private static System.Collections.Generic.List<IOperation> SplitOrArms(IOperation op)
        {
            var list = new System.Collections.Generic.List<IOperation>();
            void Add(IOperation cur)
            {
                if (ValidityTests.StripConversions(cur) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalOr } orOp)
                {
                    Add(orOp.LeftOperand);
                    Add(orOp.RightOperand);
                }
                else
                {
                    list.Add(cur);
                }
            }

            Add(op);
            return list;
        }

        private static bool IsNullOrZeroCheck(IOperation arm) =>
            ValidityTests.StripConversions(arm) switch
            {
                IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } } => true,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.LessThanOrEqual } bin =>
                    ConstantReads.IsNull(bin.LeftOperand)
                    || ConstantReads.IsZero(bin.LeftOperand)
                    || ConstantReads.IsNull(bin.RightOperand)
                    || ConstantReads.IsZero(bin.RightOperand),
                _ => false,
            };

        private static bool RegionEndsWithUnconditionalReturn(System.Collections.Generic.List<IOperation> region) =>
            region.Count > 0 && region[region.Count - 1] is IReturnOperation { Kind: OperationKind.Return, ReturnedValue: not null };

        private bool EnclosingDescendantsLoopVisitsChildren(IConditionalOperation conditional)
        {
            if (_Scope(conditional) is not { } scope)
            {
                return false;
            }

            var loops = StateWrites.EnclosingLoops(conditional, scope).OfType<IForEachLoopOperation>().ToList();
            bool skippedInnermost = false;
            foreach (var outer in loops)
            {
                if (!skippedInnermost)
                {
                    skippedInnermost = true;
                    continue;
                }

                if (outer.Collection.DescendantsAndSelf().OfType<IInvocationOperation>().Any(c =>
                    (UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, c.TargetMethod)
                        || UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(c.TargetMethod.ContainingType, "Microsoft.CodeAnalysis.Operations.OperationExtensions"))
                    && string.Equals(c.TargetMethod.Name, "DescendantsAndSelf", StringComparison.Ordinal)))
                {
                    return true;
                }
            }

            return false;

            static IOperation? _Scope(IOperation op) => StateWrites.ScopeOf(op);
        }

        private bool ContainingTypeHasPairwiseInequalityRefusal()
        {
            if (_containing?.ContainingType is not { } owner)
            {
                return false;
            }

            var map = PairwiseInequalityMethodsCache.GetValue(
                _model.Compilation,
                static _ => new System.Collections.Concurrent.ConcurrentDictionary<INamedTypeSymbol, ImmutableArray<IMethodSymbol>>(SymbolEqualityComparer.Default));
            var methods = map.GetOrAdd(owner.OriginalDefinition, ComputePairwiseInequalityMethods);
            var ownDef = _containing.OriginalDefinition;
            return methods.Any(m => !SymbolEqualityComparer.Default.Equals(m, ownDef));
        }

        private ImmutableArray<IMethodSymbol> ComputePairwiseInequalityMethods(INamedTypeSymbol owner)
        {
            var builder = ImmutableArray.CreateBuilder<IMethodSymbol>();
            foreach (var member in owner.GetMembers().OfType<IMethodSymbol>())
            {
                if (!TryGetCompilationMethodBody(member, out var body) || body is null)
                {
                    continue;
                }

                var found = false;
                foreach (var loop in body.DescendantsAndSelf().OfType<ILoopOperation>())
                {
                    foreach (var check in loop.Body.DescendantsAndSelf().OfType<IConditionalOperation>())
                    {
                        if (check.Condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(b => b.OperatorKind == BinaryOperatorKind.NotEquals)
                            && (check.WhenTrue.DescendantsAndSelf().OfType<IThrowOperation>().Any()
                                || check.WhenTrue.DescendantsAndSelf().OfType<IReturnOperation>().Any(r =>
                                    r.ReturnedValue is { } retVal
                                    && (ConstantReads.IsFalse(retVal) || ConstantReads.IsNegativeNumber(retVal)))))
                        {
                            builder.Add(member.OriginalDefinition);
                            found = true;
                            break;
                        }
                    }

                    if (found)
                    {
                        break;
                    }
                }
            }

            return builder.ToImmutable();
        }

        private static bool IsBitwiseOrZeroFastPathContinue(IConditionalOperation conditional, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (firesWhenConditionFalse
                || ValidityTests.StripConversions(conditional.Condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq)
            {
                return false;
            }

            var nonZeroSide = ValidityTests.StripConversions(eq.RightOperand) is { ConstantValue: { HasValue: true, Value: var rv } } && ConstantReads.CompareNumbers(rv, 0) == 0
                ? ValidityTests.StripConversions(eq.LeftOperand)
                : ValidityTests.StripConversions(eq.LeftOperand) is { ConstantValue: { HasValue: true, Value: var lv } } && ConstantReads.CompareNumbers(lv, 0) == 0
                    ? ValidityTests.StripConversions(eq.RightOperand)
                    : null;
            if (nonZeroSide is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Or })
            {
                return false;
            }

            var compoundAssignments = region.SelectMany(r => r.DescendantsAndSelf().OfType<ICompoundAssignmentOperation>()).ToList();
            return compoundAssignments.Count > 0
                && compoundAssignments.All(c => c.OperatorKind == BinaryOperatorKind.Or)
                && !region.Any(r => r.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Any(s => s.Target is not ILocalReferenceOperation));
        }

        private bool RegionIsPureValidator(System.Collections.Generic.List<IOperation> region)
        {
            if (_containing is not IMethodSymbol { ReturnsVoid: true } method
                || method.Parameters.Any(p => p.RefKind is RefKind.Out or RefKind.Ref))
            {
                return false;
            }

            return IsPureValidatorRoots(region) || (_body is not null && IsPureValidatorRoots(new System.Collections.Generic.List<IOperation> { _body }));
        }

        private bool IsPureValidatorRoots(System.Collections.Generic.List<IOperation> roots)
        {
            bool hasThrow = false;
            foreach (var root in roots)
            {
                foreach (var node in root.DescendantsAndSelf())
                {
                    if (node is IThrowOperation)
                    {
                        hasThrow = true;
                        continue;
                    }

                    if (node is IInvocationOperation call)
                    {
                        if (IsThrowHelper(call) || IsDoesNotReturn(call))
                        {
                            hasThrow = true;
                            continue;
                        }

                        if (!UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, call.TargetMethod)
                            && (!TryGetCompilationMethodBody(call.TargetMethod, out var body)
                                || body is null
                                || StateWrites.Of(body, null).Any(w => w.Symbol is not ILocalSymbol)
                                || DoesWork(call.TargetMethod, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))))
                        {
                            return false;
                        }

                        if (StateWrites.ChangesItsReceiver(call) && call.Instance is not null && StateWrites.Referenced(call.Instance).Any(s => s is not ILocalSymbol))
                        {
                            return false;
                        }
                    }
                }

                if (StateWrites.Of(root, null).Any(w => w.Symbol is not ILocalSymbol))
                {
                    return false;
                }
            }

            return hasThrow;
        }

        private bool IsPureBooleanExistenceScanLoop(IOperation condition, System.Collections.Generic.List<IOperation> region)
        {
            if (_containing is not IMethodSymbol { ReturnType.SpecialType: SpecialType.System_Boolean } method
                || method.Parameters.Any(p => p.RefKind is RefKind.Out or RefKind.Ref)
                || ConditionCallsOpaqueNonSdkMethod(condition)
                || region.Any(r => StateWrites.Of(r, null).Any(w => w.Symbol is not ILocalSymbol
                    && w.Symbol is not IParameterSymbol { RefKind: RefKind.None, Type.SpecialType: SpecialType.System_Boolean }
                    && !(w.Symbol is IParameterSymbol { RefKind: RefKind.None } setParam && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(setParam.Type, "System.Collections.Generic.HashSet`1")))))
            {
                return false;
            }

            bool hasConditionalBoolReturn = region.Any(r => r.DescendantsAndSelf().OfType<IReturnOperation>().Any(ret =>
                ret.Kind == OperationKind.Return && ret.ReturnedValue?.ConstantValue is { HasValue: true, Value: bool }));
            bool hasBoolOrAccumulator = _body is not null
                && region.Any(r => r.DescendantsAndSelf().OfType<ICompoundAssignmentOperation>().Any(ca =>
                    ca.OperatorKind is BinaryOperatorKind.Or or BinaryOperatorKind.ConditionalOr
                    && ca.Target.Type?.SpecialType == SpecialType.System_Boolean
                    && ReferencedSymbol(ca.Target) is { } acc
                    && _body.DescendantsAndSelf().OfType<IReturnOperation>().Any(ret =>
                        ret.Kind == OperationKind.Return
                        && ret.ReturnedValue is not null
                        && StateWrites.Referenced(ret.ReturnedValue).Contains(acc, SymbolEqualityComparer.Default))));
            if (!hasConditionalBoolReturn && !hasBoolOrAccumulator)
            {
                return false;
            }

            foreach (var call in region.SelectMany(r => r.DescendantsAndSelf().OfType<IInvocationOperation>()))
            {
                if (StateWrites.ChangesItsReceiver(call)
                    && call.Instance is not null
                    && StateWrites.Referenced(call.Instance).Any(s => s is not ILocalSymbol
                        && !(s is IParameterSymbol { RefKind: RefKind.None } sp && UnnecessaryGuardGuard.Facts.Engine.WellKnown.IsLibraryType(sp.Type, "System.Collections.Generic.HashSet`1"))))
                {
                    return false;
                }
            }

            return true;
        }

        private bool ConditionCallsOpaqueNonSdkMethod(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                call.TargetMethod.MethodKind != MethodKind.DelegateInvoke
                && !UnnecessaryGuardGuard.Facts.Engine.DotNetAssemblies.ShipsWithSdk(_model.Compilation, call.TargetMethod)
                && (!TryGetCompilationMethodBody(call.TargetMethod, out var calleeBody)
                    || calleeBody is null
                    || TreeCallsExternOrOpaqueField(calleeBody, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))));

        private bool ConditionHasZeroOrLiteralLengthOrFloatValidity(IOperation condition)
        {
            foreach (var node in condition.DescendantsAndSelf())
            {
                if (node is IBinaryOperation bin)
                {
                    var l = ValidityTests.StripConversions(bin.LeftOperand);
                    var r = ValidityTests.StripConversions(bin.RightOperand);
                    if (bin.OperatorKind == BinaryOperatorKind.Equals
                        && ((l is not null && ConstantReads.IsZero(l) && l.Type?.TypeKind != TypeKind.Enum)
                            || (r is not null && ConstantReads.IsZero(r) && r.Type?.TypeKind != TypeKind.Enum)))
                    {
                        return true;
                    }

                    if ((IsSizePropertyRead(l) && r is { ConstantValue: { HasValue: true, Value: var lrv } } && ConstantReads.CompareNumbers(lrv, 0) != 0)
                        || (IsSizePropertyRead(r) && l is { ConstantValue: { HasValue: true, Value: var llv } } && ConstantReads.CompareNumbers(llv, 0) != 0))
                    {
                        return true;
                    }
                }
                else if (node is IInvocationOperation call
                    && call.TargetMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                    && call.Arguments.Length == 1
                    && call.Arguments[0].Value.Type?.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
                {
                    return true;
                }
                else if (node is IIsPatternOperation { Pattern: IConstantPatternOperation { Value.ConstantValue: { HasValue: true, Value: null } } }
                    or IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals, RightOperand.ConstantValue: { HasValue: true, Value: null } })
                {
                    return true;
                }
            }

            return false;
        }

        private static bool HasSingleElement(ImmutableArray<IOperation> items)
        {
            var enumerator = items.GetEnumerator();
            return enumerator.MoveNext() && !enumerator.MoveNext();
        }

        private static bool HasMultipleElements(System.Collections.Generic.List<IOperation> items)
        {
            using var enumerator = items.GetEnumerator();
            return enumerator.MoveNext() && enumerator.MoveNext();
        }

        private static bool IsIteratorYieldBreak(IOperation exitingBranch) =>
            exitingBranch.DescendantsAndSelf().OfType<IReturnOperation>().Any(static ret => ret.Kind == OperationKind.YieldBreak);

        private bool ConditionReadsAnalyzerConfigOptions(IOperation condition)
        {
            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.Diagnostics.AnalyzerConfigOptions") is not { } optionsType)
            {
                return false;
            }

            var visited = new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            return TreeCallsAnalyzerConfigTryGetValue(condition, optionsType, visited);
        }

        private bool TreeCallsAnalyzerConfigTryGetValue(IOperation root, INamedTypeSymbol optionsType, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            foreach (var call in root.DescendantsAndSelf().OfType<IInvocationOperation>())
            {
                if (SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, optionsType)
                    && string.Equals(call.TargetMethod.Name, "TryGetValue", StringComparison.Ordinal))
                {
                    return true;
                }

                if (visited.Add(call.TargetMethod.OriginalDefinition)
                    && TryGetCompilationMethodBody(call.TargetMethod, out var calleeBody)
                    && calleeBody is not null
                    && TreeCallsAnalyzerConfigTryGetValue(calleeBody, optionsType, visited))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsInternalNonStubHelperOrSinkBypass(IOperation condition, System.Collections.Generic.List<IOperation> region)
        {
            if (_containing is not IMethodSymbol { ContainingType: { } owner } containingMethod
                || UnnecessaryGuardGuard.Facts.Engine.FactContext.IsExternallyVisible(owner)
                || UnnecessaryGuardGuard.Facts.Engine.FactContext.IsExternallyVisible(containingMethod)
                || TypeOrEnclosingDerivesFromDiagnosticAnalyzer(owner)
                || ConditionTestsNumericOrNativeZero(condition)
                || ConditionCallsSourceStubMethod(condition)
                || (containingMethod.ReturnType.SpecialType == SpecialType.System_Boolean
                    && !RegionMutatesNonLocalState(region, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default)))
                || region.Any(static r => r.DescendantsAndSelf().Any(static n => n is ITryOperation || n.Type?.TypeKind == TypeKind.Pointer)))
            {
                return false;
            }

            var visited = new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            return region.All(r => RegionTreeIsInternalNonStubOrSink(r, visited, depth: 0));
        }

        private bool ConditionCallsSourceStubMethod(IOperation condition) =>
            TreeCallsExternOrOpaqueField(condition, new System.Collections.Generic.HashSet<IMethodSymbol>(SymbolEqualityComparer.Default))
            || condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(call.TargetMethod, _model.Compilation)
                && !call.TargetMethod.IsAbstract
                && !call.TargetMethod.IsVirtual
                && call.TargetMethod.ContainingType?.TypeKind != TypeKind.Interface
                && (!TryGetCompilationMethodBody(call.TargetMethod, out var calleeBody) || calleeBody is null || IsEmptyOrDefaultStubBody(calleeBody)));

        private bool TreeCallsExternOrOpaqueField(IOperation root, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            foreach (var call in root.DescendantsAndSelf().OfType<IInvocationOperation>())
            {
                if (call.TargetMethod.IsExtern)
                {
                    return true;
                }

                if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(call.TargetMethod, _model.Compilation)
                    && visited.Add(call.TargetMethod.OriginalDefinition)
                    && TryGetCompilationMethodBody(call.TargetMethod, out var calleeBody)
                    && calleeBody is not null
                    && TreeCallsExternOrOpaqueField(calleeBody, visited))
                {
                    return true;
                }
            }

            return false;
        }

        private bool RegionMutatesNonLocalState(System.Collections.Generic.List<IOperation> roots, System.Collections.Generic.HashSet<IMethodSymbol> visited)
        {
            foreach (var root in roots)
            {
                if (StateWrites.Of(root, null).Any(static w => w.Symbol is not ILocalSymbol))
                {
                    return true;
                }

                foreach (var call in root.DescendantsAndSelf().OfType<IInvocationOperation>())
                {
                    if (call.Instance is { } receiver
                        && CollectionStores.IsStore(call)
                        && StateWrites.Referenced(receiver).Any(static s => s is not ILocalSymbol))
                    {
                        return true;
                    }

                    if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(call.TargetMethod, _model.Compilation)
                        && visited.Add(call.TargetMethod.OriginalDefinition)
                        && TryGetCompilationMethodBody(call.TargetMethod, out var calleeBody)
                        && calleeBody is not null
                        && RegionMutatesNonLocalState(new System.Collections.Generic.List<IOperation> { calleeBody }, visited))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool TypeOrEnclosingDerivesFromDiagnosticAnalyzer(INamedTypeSymbol type)
        {
            for (INamedTypeSymbol? current = type; current is not null; current = current.ContainingType)
            {
                if (DerivesFromDiagnosticAnalyzer(current))
                {
                    return true;
                }
            }

            return false;
        }

        private bool RegionTreeIsInternalNonStubOrSink(IOperation root, System.Collections.Generic.HashSet<IMethodSymbol> visited, int depth)
        {
            var read = (depth == 0 ? TopBypassBodies : CalleeBypassBodies).GetValue(root, key => ReadBypassBody(key, depth == 0));
            return read.Passes && read.Callees.All(callee => !visited.Add(callee.Target) || RegionTreeIsInternalNonStubOrSink(callee.Body, visited, depth + 1));
        }

        // What one body says by itself, whoever asks: it is read once, and each question only follows its callees. Reading it again
        // for every guard walked the same trees and asked for the same bodies over and over. The first body of a question is held to
        // more than the ones it calls, so the two are kept apart.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IOperation, BypassBody> TopBypassBodies = new();

        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<IOperation, BypassBody> CalleeBypassBodies = new();

        private sealed record BypassBody(bool Passes, System.Collections.Generic.List<(IMethodSymbol Target, IOperation Body)> Callees);

        private BypassBody ReadBypassBody(IOperation root, bool first)
        {
            var callees = new System.Collections.Generic.List<(IMethodSymbol Target, IOperation Body)>();
            var fails = new BypassBody(Passes: false, callees);
            if ((first && root.DescendantsAndSelf().Any(static n => n is ITryOperation || n.Type?.TypeKind == TypeKind.Pointer))
                || StateWrites.Of(root, null).Any(write => !IsAllowedInternalBypassWrite(write)))
            {
                return fails;
            }

            var consoleType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "System.Console");
            var cfgType = first ? UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph") : null;
            foreach (var call in root.DescendantsAndSelf().OfType<IInvocationOperation>())
            {
                var target = call.TargetMethod;
                if (target.IsExtern
                    || (consoleType is not null && SymbolEqualityComparer.Default.Equals(target.ContainingType, consoleType))
                    || (cfgType is not null && SymbolEqualityComparer.Default.Equals(target.ContainingType, cfgType)))
                {
                    return fails;
                }

                if (target.MethodKind == MethodKind.DelegateInvoke
                    || !UnnecessaryGuardGuard.Facts.Engine.WellKnown.HasSourceLocation(target, _model.Compilation)
                    || target.IsAbstract
                    || target.IsVirtual
                    || (target.IsOverride && !target.IsSealed)
                    || target.ContainingType?.TypeKind == TypeKind.Interface)
                {
                    continue;
                }

                if (!TryGetCompilationMethodBody(target, out var calleeBody)
                    || calleeBody is null
                    || (first && !target.IsVirtual && IsEmptyOrDefaultStubBody(calleeBody)))
                {
                    return fails;
                }

                callees.Add((target.OriginalDefinition, calleeBody));
            }

            return new BypassBody(Passes: true, callees);
        }


        private bool IsAllowedInternalBypassWrite(StateWrite write) =>
            write.Symbol is ILocalSymbol
            || (write.Symbol is IParameterSymbol p
                && p.Type is not IArrayTypeSymbol
                && !UnnecessaryGuardGuard.Facts.Engine.FactContext.IsSpanType(p.Type, _model.Compilation))
            || ((write.Symbol is IFieldSymbol or IPropertySymbol)
                && write.Symbol.ContainingType is { } wt
                && SymbolEqualityComparer.Default.Equals(wt.ContainingAssembly, _model.Compilation.Assembly)
                && !UnnecessaryGuardGuard.Facts.Engine.FactContext.IsExternallyVisible(wt)
                && !TypeOrEnclosingDerivesFromDiagnosticAnalyzer(wt));

        private bool DerivesFromDiagnosticAnalyzer(INamedTypeSymbol type)
        {
            if (UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.Diagnostics.DiagnosticAnalyzer") is not { } analyzerBase)
            {
                return false;
            }

            for (INamedTypeSymbol? current = type; current is not null; current = current.BaseType)
            {
                if (SymbolEqualityComparer.Default.Equals(current.OriginalDefinition, analyzerBase))
                {
                    return true;
                }
            }

            return false;
        }

        private bool ConditionTestsNumericOrNativeZero(IOperation condition)
        {
            foreach (var bin in condition.DescendantsAndSelf().OfType<IBinaryOperation>())
            {
                if (bin.OperatorKind is not (BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals))
                {
                    continue;
                }

                var l = ValidityTests.StripConversions(bin.LeftOperand);
                var r = ValidityTests.StripConversions(bin.RightOperand);
                if ((l is not null && l.Type?.TypeKind != TypeKind.Enum && (ConstantReads.IsZero(l) || IsNativeZeroField(l)) && !IsLocalSizePropertyRead(r))
                    || (r is not null && r.Type?.TypeKind != TypeKind.Enum && (ConstantReads.IsZero(r) || IsNativeZeroField(r)) && !IsLocalSizePropertyRead(l)))
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsLocalSizePropertyRead(IOperation? op) =>
            op is IPropertyReferenceOperation { Instance: var inst } && IsSizePropertyRead(op) && ValidityTests.StripConversions(inst) is ILocalReferenceOperation;

        private static bool IsNativeZeroField(IOperation op) =>
            op is IFieldReferenceOperation { Field: { IsStatic: true, Name: "Zero", ContainingType.SpecialType: SpecialType.System_IntPtr or SpecialType.System_UIntPtr } };

        private static bool IsEmptyOrDefaultStubBody(IOperation body)
        {
            var block = body switch
            {
                IMethodBodyOperation m => m.BlockBody ?? m.ExpressionBody,
                IConstructorBodyOperation c => c.BlockBody ?? c.ExpressionBody,
                ILocalFunctionOperation l => l.Body,
                IBlockOperation b => b,
                _ => null,
            };
            if (block is null || block.Operations.IsEmpty)
            {
                return true;
            }

            if (!HasSingleElement(block.Operations) || block.Operations[0] is not IReturnOperation { ReturnedValue: { } ret })
            {
                return false;
            }

            return ValidityTests.StripConversions(ret) is IDefaultValueOperation
                || (ValidityTests.StripConversions(ret) is ILiteralOperation { ConstantValue: { HasValue: true, Value: null } });
        }

        private bool IsStaticEmptyCollectionFallback(IOperation operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            return stripped switch
            {
                ICollectionExpressionOperation { Elements.IsEmpty: true } => true,
                IArrayCreationOperation { Type: IArrayTypeSymbol { IsSZArray: true } } creation when ConstantReads.IsZero(creation.DimensionSizes[0]) => true,
                IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } field } =>
                    field.Type is IArrayTypeSymbol
                    && field.DeclarationsIn(_model.Compilation).FirstOrDefault()?.GetSyntax() is VariableDeclaratorSyntax { Initializer.Value: var init }
                    && init.ToString().Contains("Empty", StringComparison.Ordinal),
                IPropertyReferenceOperation { Property: { IsStatic: true, Name: "Empty" } } => true,
                _ => false,
            };
        }

        private bool BypassedOnlyBuildsLocalResult(System.Collections.Generic.List<IOperation> region, bool isDrop)
        {
            if (_containing is not IMethodSymbol method
                || (method.ReturnsVoid && !method.Parameters.Any(p => p.RefKind == RefKind.Out || IsOutputOnlyParameter(p)))
                || _body is null)
            {
                return false;
            }

            var diagnosticType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.Diagnostic");
            var cfgType = UnnecessaryGuardGuard.Facts.Engine.WellKnown.ResolveType(_model.Compilation, "Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowGraph");
            bool sawLocalOrOutWrite = false;
            foreach (var root in region)
            {
                foreach (var write in StateWrites.Of(root, null))
                {
                    if ((write.Symbol is ILocalSymbol local && _body.Syntax.Span.Contains(local.DeclaringSyntaxReferences.FirstOrDefault()?.Span ?? default))
                        || (write.Symbol is IParameterSymbol outOrAcc && (outOrAcc.RefKind == RefKind.Out || IsOutputOnlyParameter(outOrAcc))))
                    {
                        sawLocalOrOutWrite = true;
                        continue;
                    }

                    return false;
                }

                sawLocalOrOutWrite |= !method.ReturnsVoid && root.DescendantsAndSelf().OfType<IReturnOperation>().Any(ret => ret.ReturnedValue is not null);
                if (root.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call => IsDisqualifyingResultCall(call, method, diagnosticType, cfgType, isDrop)))
                {
                    return false;
                }
            }

            return sawLocalOrOutWrite;
        }

        private bool IsDisqualifyingResultCall(IInvocationOperation call, IMethodSymbol method, INamedTypeSymbol? diagnosticType, INamedTypeSymbol? cfgType, bool isDrop) =>
            (diagnosticType is not null && (SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, diagnosticType)
                    || call.Arguments.Any(a => TypeMentions(a.Value.Type, diagnosticType))))
            || (cfgType is not null && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, cfgType))
            || SiteColumnRules.IsDiagnosticReport(_model.Compilation, call)
            || SiteColumnRules.IsLogging(_model.Compilation, call)
            || (isDrop
                && !call.TargetMethod.IsStatic
                && call.Instance is IInstanceReferenceOperation
                && SymbolEqualityComparer.Default.Equals(call.TargetMethod.ContainingType?.OriginalDefinition, method.ContainingType?.OriginalDefinition));

        private static bool TypeMentions(ITypeSymbol? type, INamedTypeSymbol target)
        {
            if (type is null)
            {
                return false;
            }

            if (SymbolEqualityComparer.Default.Equals(type.OriginalDefinition, target))
            {
                return true;
            }

            return type is INamedTypeSymbol named
                && (named.TypeArguments.Any(arg => TypeMentions(arg, target))
                    || TypeMentions(named.ContainingType, target));
        }

        private static bool ConditionHasDictionaryLookup(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IInvocationOperation>().Any(CollectionStores.IsDictionaryLookup);

        private static bool ConditionHasFloatingPointArithmeticComparison(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(cmp =>
                cmp.OperatorKind is BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                && (cmp.LeftOperand.Type?.SpecialType is SpecialType.System_Single or SpecialType.System_Double)
                && (ValidityTests.StripConversions(cmp.LeftOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract }
                    || ValidityTests.StripConversions(cmp.RightOperand) is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract }));

        private static bool ConditionIsGuardedByBoolParameterBeforeRemove(IConditionalOperation conditional, System.Collections.Generic.List<IOperation> region) =>
            ValidityTests.StripConversions(conditional.Condition) is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp
            && FirstAndOperand(andOp) is IParameterReferenceOperation { Parameter.Type.SpecialType: SpecialType.System_Boolean }
            && region.Any(stmt => stmt.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                string.Equals(call.TargetMethod.Name, "Remove", StringComparison.Ordinal) && StateWrites.ChangesItsReceiver(call)));

        private static IOperation? FirstAndOperand(IOperation operation)
        {
            var current = ValidityTests.StripConversions(operation);
            while (current is IBinaryOperation { OperatorKind: BinaryOperatorKind.ConditionalAnd } andOp)
            {
                current = ValidityTests.StripConversions(andOp.LeftOperand);
            }

            return current;
        }

        private static bool IsTypeArgumentsEmptyGuard(IConditionalOperation conditional, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (firesWhenConditionFalse
                || ValidityTests.StripConversions(conditional.Condition) is not IUnaryOperation { OperatorKind: UnaryOperatorKind.Not, Operand: var operand }
                || ValidityTests.StripConversions(operand) is not IPropertyReferenceOperation { Property: { Name: "IsGenericType" or "IsGenericMethod" } prop })
            {
                return false;
            }

            return WellKnown.IsLibraryType(prop.ContainingType, "Microsoft.CodeAnalysis.INamedTypeSymbol", "Microsoft.CodeAnalysis.IMethodSymbol")
                && region.All(stmt => stmt is IForEachLoopOperation { Collection: var col }
                    && ValidityTests.StripConversions(col) is IPropertyReferenceOperation { Property: { Name: "TypeArguments" } taProp }
                    && WellKnown.IsLibraryType(taProp.ContainingType, "Microsoft.CodeAnalysis.INamedTypeSymbol", "Microsoft.CodeAnalysis.IMethodSymbol"));
        }

        private bool IsExclusionTwoNullMeansAbsent(IConditionalOperation conditional, bool firesWhenConditionFalse)
        {
            if (firesWhenConditionFalse)
            {
                return false;
            }

            if (IsDirectCfgBranchDestinationAbsentCheck(conditional.Condition))
            {
                return true;
            }

            if (TestedNullOperand(conditional.Condition) is not IParameterReferenceOperation { Parameter: var param })
            {
                return false;
            }

            var calls = CallerProcessing.CallersOf(_model.Compilation, conditional);
            if (calls is not { Count: > 0 })
            {
                return false;
            }

            return calls.All(call =>
            {
                if (call.Model.GetOperation(call.Syntax) is not IInvocationOperation inv
                    || inv.Arguments.FirstOrDefault(a => a.Parameter?.Ordinal == param.Ordinal) is not { } arg)
                {
                    return false;
                }

                return IsAbsentOrAsCastArgument(arg.Value, StateWrites.ScopeOf(inv));
            });
        }

        private static bool IsAbsentOrAsCastArgument(IOperation argumentValue, IOperation callerScope)
        {
            var stripped = ValidityTests.StripConversions(argumentValue);
            switch (stripped)
            {
                case IConversionOperation { IsTryCast: true }:
                    return true;
                case IPropertyReferenceOperation { Property: { Name: "ConditionalSuccessor" or "FallThroughSuccessor", ContainingType: var owner } }
                    when WellKnown.IsLibraryType(owner, "Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock"):
                    return true;
                case IParameterReferenceOperation { Parameter.Type.NullableAnnotation: not NullableAnnotation.Annotated }:
                    return true;
                case ILocalReferenceOperation { Local: var local }:
                    if (local.Type.NullableAnnotation != NullableAnnotation.Annotated)
                    {
                        return true;
                    }

                    var init = callerScope.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>()
                        .FirstOrDefault(d => SymbolEqualityComparer.Default.Equals(d.Symbol, local))?.Initializer?.Value;
                    return init is not null && ContainsAsCast(init);
                default:
                    return stripped?.Type is { NullableAnnotation: not NullableAnnotation.Annotated };
            }
        }

        private static bool ContainsAsCast(IOperation operation) =>
            operation.DescendantsAndSelf().Any(node =>
                node is IConversionOperation { IsTryCast: true }
                || node.Syntax is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.AsExpression });

        private bool IsDirectCfgBranchDestinationAbsentCheck(IOperation condition) =>
            SplitOrArms(condition).Any(IsSingleCfgBranchDestinationAbsentArm);

        private bool IsSingleCfgBranchDestinationAbsentArm(IOperation arm)
        {
            var operand = TestedNullOperand(arm)
                ?? (ValidityTests.StripConversions(arm) is IIsPatternOperation { Pattern: INegatedPatternOperation, Value: var patVal } ? patVal : null);
            var stripped = ValidityTests.StripConversions(operand);
            if (stripped is IConditionalAccessOperation condAccess)
            {
                stripped = ValidityTests.StripConversions(condAccess.WhenNotNull);
            }

            return stripped is IPropertyReferenceOperation { Property: var prop }
                && ((string.Equals(prop.Name, "Destination", StringComparison.Ordinal)
                        && WellKnown.IsType(prop.ContainingType, _model.Compilation, "Microsoft.CodeAnalysis.FlowAnalysis.ControlFlowBranch"))
                    || (prop.Name is "ConditionalSuccessor" or "FallThroughSuccessor"
                        && WellKnown.IsType(prop.ContainingType, _model.Compilation, "Microsoft.CodeAnalysis.FlowAnalysis.BasicBlock")));
        }

        private static bool IsPointerLoopNullStop(IConditionalOperation conditional) =>
            TestedNullOperand(conditional.Condition) is { Type.TypeKind: TypeKind.Pointer };

        private bool TryRecordEmptyLocalReturnReplace(IConditionalOperation conditional, IfStatementSyntax ifStatement, ExitInfo? thenExit, ExitInfo? elseExit)
        {
            if (thenExit?.Kind != GuardKind.Replace
                || elseExit is not null
                || ReturnOf(conditional.WhenTrue)?.ReturnedValue is not { } returnedValue
                || ValidityTests.StripConversions(returnedValue) is not ILocalReferenceOperation returnedLocal
                || !SymbolEqualityComparer.Default.Equals(returnedLocal.Local, TerminalReturnLocalUnchecked())
                || EmptyLocalValue(conditional, conditional.WhenTrue, returnedLocal.Local) is not { } emptyValue)
            {
                return false;
            }

            var span = TextSpan.FromBounds(ifStatement.IfKeyword.SpanStart, ifStatement.CloseParenToken.Span.End);
            var columns = SiteColumnRules.Of(
                _model.Compilation,
                SiteColumns.FailingName(ValidityTests.FailingSide(conditional.Condition)),
                GuardKind.Replace,
                SiteColumnRules.Branch(conditional.WhenTrue),
                _returnType,
                emptyValue);
            AddGuard(
                ifStatement,
                conditional,
                Location.Create(ifStatement.SyntaxTree, span),
                ifStatement.Condition.ToString(),
                GuardKind.Replace,
                Flatten(conditional.Condition),
                firesWhenConditionFalse: false,
                exceptionType: null,
                columns,
                narrowingOnly: true);
            return true;
        }

        private static IOperation? EmptyLocalValue(IConditionalOperation conditional, IOperation branch, ILocalSymbol local)
        {
            var assignedInBranch = LastAssignedValueInBranch(branch, local);
            if (assignedInBranch is not null)
            {
                return SiteColumnRules.IsEmptyValue(ValidityTests.StripConversions(assignedInBranch)) ? assignedInBranch : null;
            }

            if (InnermostLoopOf(conditional) is not null || conditional.Parent is not IBlockOperation block)
            {
                return null;
            }

            var initial = InitializerValueOf(block, conditional, local);
            return initial is not null && SiteColumnRules.IsEmptyValue(ValidityTests.StripConversions(initial)) ? initial : null;
        }

        private static IOperation? LastAssignedValueInBranch(IOperation branch, ILocalSymbol local)
        {
            IOperation? assigned = null;
            foreach (var statement in BlockOperationsOf(branch))
            {
                if (statement is IExpressionStatementOperation { Operation: ISimpleAssignmentOperation assignment }
                    && ValidityTests.StripConversions(assignment.Target) is ILocalReferenceOperation target
                    && SymbolEqualityComparer.Default.Equals(target.Local, local))
                {
                    assigned = assignment.Value;
                }
                else if (StateWrites.Of(statement, null).Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, local)))
                {
                    assigned = null;
                }
            }

            return assigned;
        }

        private static IOperation? InitializerValueOf(IBlockOperation block, IConditionalOperation conditional, ILocalSymbol local)
        {
            IOperation? initial = null;
            foreach (var statement in block.Operations)
            {
                if (ReferenceEquals(statement, conditional))
                {
                    break;
                }

                if (statement is IVariableDeclarationGroupOperation group
                    && group.Declarations.SelectMany(declaration => declaration.Declarators).FirstOrDefault(declarator => SymbolEqualityComparer.Default.Equals(declarator.Symbol, local)) is { } found)
                {
                    initial = found.Initializer?.Value;
                }

                if (StateWrites.Of(statement, null).Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, local)))
                {
                    return null;
                }
            }

            return StateWrites.Of(conditional.WhenTrue, null).Any(write => SymbolEqualityComparer.Default.Equals(write.Symbol, local))
                ? null
                : initial;
        }

        private bool RegionCallsContainingMethod(System.Collections.Generic.List<IOperation> region) =>
            _containing is IMethodSymbol self
            && region.Any(statement => statement.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                SymbolEqualityComparer.Default.Equals((call.TargetMethod.ReducedFrom ?? call.TargetMethod).OriginalDefinition, self.OriginalDefinition)));

        private bool IsUnprovenBoundaryOfTheSkippedWork(IOperation condition, System.Collections.Generic.List<IOperation> region) =>
            IsUnprovenReturnBoundaryCondition(condition) && !TestsAnElementTheSkippedWorkNeverReads(condition, region);

        // `var x = items[0]; if (x == 0) return;` before work that reads neither: the zero is a value the input holds, not a size that
        // leaves the work nothing to do. The copies are followed to where the value comes from, however many there are.
        private bool TestsAnElementTheSkippedWorkNeverReads(IOperation condition, System.Collections.Generic.List<IOperation> region)
        {
            if (ValidityTests.StripConversions(condition) is not IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } equals)
            {
                return false;
            }

            var tested = ValidityTests.StripConversions(equals.RightOperand.ConstantValue.HasValue ? equals.LeftOperand : equals.RightOperand);
            var followed = new System.Collections.Generic.HashSet<ISymbol>(SymbolEqualityComparer.Default);
            while (tested is ILocalReferenceOperation local && followed.Add(local.Local) && WritesOf(local.Local) is [var only])
            {
                tested = ValidityTests.StripConversions(only.Value);
            }

            if (tested is not IArrayElementReferenceOperation { ArrayReference: IParameterReferenceOperation array })
            {
                return false;
            }

            followed.Add(array.Parameter);
            return !region.Any(root => root.DescendantsAndSelf().Any(node => node switch
            {
                ILocalReferenceOperation read => followed.Contains(read.Local),
                IParameterReferenceOperation read => followed.Contains(read.Parameter),
                _ => false,
            }));
        }

        private bool IsUnprovenReturnBoundaryCondition(IOperation condition)
        {
            var stripped = ValidityTests.StripConversions(condition);
            switch (stripped)
            {
                case IPropertyReferenceOperation { Property: var emptyProp }
                    when WellKnown.IsEmptiness(emptyProp, _model.Compilation)
                        || (string.Equals(emptyProp.Name, "IsDefaultOrEmpty", StringComparison.Ordinal) && WellKnown.IsType(emptyProp.ContainingType, _model.Compilation, "System.Collections.Immutable.ImmutableArray`1")):
                    return true;
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } eq:
                    var l = ValidityTests.StripConversions(eq.LeftOperand);
                    var r = ValidityTests.StripConversions(eq.RightOperand);
                    if ((l is { ConstantValue.HasValue: true } && ConstantReads.CompareNumbers(l.ConstantValue.Value, 0) == 0)
                        || (r is { ConstantValue.HasValue: true } && ConstantReads.CompareNumbers(r.ConstantValue.Value, 0) == 0))
                    {
                        return true;
                    }

                    return l is IParameterReferenceOperation && r is IParameterReferenceOperation && ValidityTests.IsNumeric(l.Type);
                case IBinaryOperation { OperatorKind: BinaryOperatorKind.LessThan or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual } rel:
                    var rl = ValidityTests.StripConversions(rel.LeftOperand);
                    var rr = ValidityTests.StripConversions(rel.RightOperand);
                    if ((IsSizePropertyRead(rl) && rr is { ConstantValue.HasValue: true })
                        || (IsSizePropertyRead(rr) && rl is { ConstantValue.HasValue: true }))
                    {
                        return true;
                    }

                    return (rl is IParameterReferenceOperation or ILocalReferenceOperation)
                        && (rr is IParameterReferenceOperation or ILocalReferenceOperation)
                        && ValidityTests.IsNumeric(rl.Type);
                default:
                    return false;
            }
        }

        private bool IsSizePropertyRead(IOperation? op) =>
            op is IPropertyReferenceOperation { Property: var prop, Instance: var inst }
            && WellKnown.IsMeasure(prop, inst?.Type, _model.Compilation);

        // "x switch { ... , _ => 5 }": the catch-all arm answers keys no other arm considers with a value built only from compile-time knowns, so
        // those keys lose their own answer by rule. What the arm catches is computed exactly from the patterns before it (DefaultArmReaches):
        // the open range above the highest bound of an integer key, or the named members an enum leaves unlisted, is the arm's own answer;
        // values below a bound or between arms, NaN, every member of an enum already listed, and string keys are not.
        private bool IsHardcodedDefaultArm(ISwitchExpressionOperation dispatch) =>
            dispatch.Arms.FirstOrDefault(arm => arm.Guard is null && CoversAll(arm.Pattern)) is { } fallback
            && IsHardcodedValue(fallback.Value)
            && DefaultArmReaches.Of(dispatch, fallback, _symbolFacts) is DefaultArmReach.Unlisted or DefaultArmReach.EveryMemberListed
            && !DownstreamUse.Of(dispatch, _containing, _symbolFacts);

        private bool IsHardcodedDefaultSection(ISwitchOperation dispatch)
        {
            if (dispatch.Cases.FirstOrDefault(section => section.Clauses.Any(clause => clause is IDefaultCaseClauseOperation)) is not { } defaultSection)
            {
                return false;
            }

            var body = BodyWithoutClosingBreak(defaultSection, dispatch);
            return body is [IReturnOperation { ReturnedValue: { } returned }]
                && IsHardcodedValue(returned)
                && DefaultArmReaches.OfStatement(dispatch, defaultSection, _symbolFacts) is DefaultArmReach.Unlisted or DefaultArmReach.EveryMemberListed
                && !DownstreamUse.ReturnedValueIsUsed(returned, _containing, _symbolFacts);
        }

        // The source of the left operand of "??": through any "?." receivers down to the root. A parameter is a value the caller hands in, so
        // a default taking its place is a loss by rule. Anything else (a property, field, call result, element, local) has a source UGG
        // does not follow, so the site stays Info.
        // The walker of a method body that was not walked: enough for the data-flow questions about "??" (CoalesceLeftRoot).
        internal GuardWalker WithBody(IOperation body)
        {
            _body = body;
            return this;
        }

        internal bool CoalesceLeftRootIsParameter(ICoalesceOperation coalesce) => string.Equals(CoalesceLeftRoot(coalesce).Kind, "parameter", StringComparison.Ordinal);

        // The root of the left operand: its kind (parameter, local, field, property, call or other) and a description kind:name@declaration.
        internal bool OperandRootIsParameter(IOperation operand) => string.Equals(OperandRoot(operand).Kind, "parameter", StringComparison.Ordinal);

        internal (string Kind, string Description) CoalesceLeftRoot(ICoalesceOperation coalesce) => OperandRoot(coalesce.Value);

        // The root of a nullable operand: the left of "??", or the receiver of GetValueOrDefault().
        private (string Kind, string Description) OperandRoot(IOperation operand)
        {
            var root = ValidityTests.StripConversions(operand);
            while (root is not null)
            {
                switch (root)
                {
                    case IConditionalAccessOperation access:
                        root = ValidityTests.StripConversions(access.Operation);
                        continue;
                    case IParenthesizedOperation parenthesized:
                        root = ValidityTests.StripConversions(parenthesized.Operand);
                        continue;
                    default:
                        return DescribeRoot(root);
                }
            }

            return ("other", "other:-");
        }

        private (string Kind, string Description) DescribeRoot(IOperation root)
        {
            if (root is ILocalReferenceOperation viaLocal && ParameterBehindLocal(viaLocal.Local, new System.Collections.Generic.HashSet<ILocalSymbol>(SymbolEqualityComparer.Default)) is { } behind)
            {
                return ("parameter", "parameter-via-local:" + behind);
            }

            var (kind, symbol) = root switch
            {
                IParameterReferenceOperation parameter => ("parameter", (ISymbol?)parameter.Parameter),
                ILocalReferenceOperation local => ("local", local.Local),
                IFieldReferenceOperation field => ("field", field.Field),
                IPropertyReferenceOperation { Property.IsIndexer: false } property => ("property", property.Property),
                IInvocationOperation call => ("call", call.TargetMethod),
                _ => ("other", null),
            };
            var declaration = symbol?.Locations.FirstOrDefault(location => location.IsInSource)?.GetLineSpan();
            var where = declaration is { } span ? span.Path + ":" + (span.StartLinePosition.Line + 1).ToString(System.Globalization.CultureInfo.InvariantCulture) : "metadata";
            return (kind, kind + ":" + (symbol?.Name ?? root.Kind.ToString()) + "@" + where);
        }

        // A local whose every write is a parameter (or another such local): the chain "x→p", or null. The writes are the declaration's
        // initializer and every assignment in the method; a compound assignment, an increment, a ref/out/address-of use, a write inside a
        // lambda or local function, a ref local, or a declaration that is no plain statement (foreach, pattern, out var, catch) is not
        // single-source.
        private string? ParameterBehindLocal(ILocalSymbol local, System.Collections.Generic.HashSet<ILocalSymbol> seen)
        {
            if (_body is null || local.IsRef || !seen.Add(local))
            {
                return null;
            }

            var values = new System.Collections.Generic.List<IOperation>();
            if (!CollectLocalWrites(local, values, out _) || values.Count == 0)
            {
                return null;
            }

            string? source = null;
            foreach (var value in values)
            {
                if (NextParameterSource(value, seen) is not { } next)
                {
                    return null;
                }

                source ??= next;
            }

            return local.Name + "→" + source;
        }

        private string? NextParameterSource(IOperation value, System.Collections.Generic.HashSet<ILocalSymbol> seen) =>
            ValidityTests.StripConversions(value) switch
            {
                IParameterReferenceOperation parameter => parameter.Parameter.Name,
                ILocalReferenceOperation other => ParameterBehindLocal(other.Local, seen),
                _ => null,
            };

        // Every write to the local in the method body into values; false when one of them is not a plain value (see ParameterBehindLocal).
        private bool CollectLocalWrites(ILocalSymbol local, System.Collections.Generic.List<IOperation> values, out IVariableDeclaratorOperation? declarator)
        {
            declarator = null;
            if (_body is null)
            {
                return false;
            }

            foreach (var node in _body.DescendantsAndSelf())
            {
                if (!TryRecordLocalWriteNode(node, _body, local, values, ref declarator))
                {
                    return false;
                }
            }

            return declarator is not null;
        }

        private static bool TryRecordLocalWriteNode(IOperation node, IOperation body, ILocalSymbol local, System.Collections.Generic.List<IOperation> values, ref IVariableDeclaratorOperation? declarator)
        {
            switch (node)
            {
                case IVariableDeclaratorOperation d when SymbolEqualityComparer.Default.Equals(d.Symbol, local):
                    if (declarator is not null)
                    {
                        return false;
                    }

                    if (d.Parent is IForEachLoopOperation forEach && ReferenceEquals(forEach.LoopControlVariable, d))
                    {
                        declarator = d;
                        values.Add(forEach.Collection);
                        return true;
                    }

                    if (d.Parent is not IVariableDeclarationOperation { Parent: IVariableDeclarationGroupOperation or IForLoopOperation or IUsingOperation })
                    {
                        return false;
                    }

                    declarator = d;
                    if (d.GetVariableInitializer() is { } init)
                    {
                        values.Add(init.Value);
                    }

                    return true;
                case IDeconstructionAssignmentOperation deconstruction when WriteTargets.AssignedBy(deconstruction).Any(written => written is ILocalReferenceOperation reference && SymbolEqualityComparer.Default.Equals(reference.Local, local)):
                    return false;
                case IAssignmentOperation assign when ValidityTests.StripConversions(assign.Target) is ILocalReferenceOperation target && SymbolEqualityComparer.Default.Equals(target.Local, local):
                    if (assign is not ISimpleAssignmentOperation simple || IsInsideNestedFunction(node, body))
                    {
                        return false;
                    }

                    values.Add(simple.Value);
                    return true;
                case IIncrementOrDecrementOperation step when ValidityTests.StripConversions(step.Target) is ILocalReferenceOperation incremented && SymbolEqualityComparer.Default.Equals(incremented.Local, local):
                case IArgumentOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } argument when ValidityTests.StripConversions(argument.Value) is ILocalReferenceOperation passed && SymbolEqualityComparer.Default.Equals(passed.Local, local):
                case IAddressOfOperation address when ValidityTests.StripConversions(address.Reference) is ILocalReferenceOperation addressed && SymbolEqualityComparer.Default.Equals(addressed.Local, local):
                case IDeclarationPatternOperation pattern when SymbolEqualityComparer.Default.Equals(pattern.DeclaredSymbol, local):
                case IDeclarationExpressionOperation expression when expression.Expression is ILocalReferenceOperation declared && SymbolEqualityComparer.Default.Equals(declared.Local, local):
                case ICatchClauseOperation catchClause when catchClause.Locals.Contains(local, SymbolEqualityComparer.Default):
                    return false;
                default:
                    return true;
            }
        }

        // "x ?? 0": the right side is a hardcoded default, so the replace is a loss by rule.
        private bool IsHardcodedDefaultCoalesce(IOperation operation) =>
            operation is ICoalesceOperation coalesce && IsHardcodedValue(coalesce.WhenNull);

        // Built only from compile-time knowns: a read of a parameter, local, instance field or instance property is not hardcoded.
        private bool IsHardcodedValue(IOperation? value) =>
            IsHardcodedValue(value, new System.Collections.Generic.HashSet<IPropertySymbol>(SymbolEqualityComparer.Default));

        // The whole expression is read, however deep; `read` holds the properties whose initialiser was already looked at.
        private bool IsHardcodedValue(IOperation? value, System.Collections.Generic.HashSet<IPropertySymbol> read)
        {
            if (value is null)
            {
                return false;
            }

            value = ValidityTests.StripConversions(value);
            bool Known(IOperation? operand) => DeepStack.RunOnSufficientStack(() => IsHardcodedValue(operand, read));
            return value switch
            {
                ILiteralOperation => true,
                IDefaultValueOperation => true,
                IFieldReferenceOperation field => field.Field.IsConst || (field.Field.IsStatic && field.Field.IsReadOnly),
                IPropertyReferenceOperation property => IsStaticGetOnlyHardcodedProperty(property.Property, read),
                ICollectionExpressionOperation collection => collection.Elements.All(Known),
                IArrayCreationOperation array => array.DimensionSizes.All(Known)
                    && (array.Initializer is null || array.Initializer.ElementValues.All(Known)),
                IInvocationOperation { Instance: null } call => call.Arguments.All(argument => Known(argument.Value)),
                IInvocationOperation call => Known(call.Instance) && call.Arguments.All(argument => Known(argument.Value)),
                IObjectCreationOperation creation => creation.Initializer is null && creation.Arguments.All(argument => Known(argument.Value)),
                _ => false,
            };
        }

        // "static T P { get; } = <hardcoded>;" declared in source: no setter, so the initializer is the only value it ever holds.
        private bool IsStaticGetOnlyHardcodedProperty(IPropertySymbol property, System.Collections.Generic.HashSet<IPropertySymbol> read)
        {
            if (!property.IsStatic || property.SetMethod is not null)
            {
                return false;
            }

            // Every part of an expression has to be hardcoded, so a property met again changes nothing: a part that isn't has already answered.
            if (!read.Add(property))
            {
                return true;
            }

            foreach (var declarationReference in property.DeclarationsIn(_model.Compilation))
            {
                if (declarationReference.GetSyntax() is not PropertyDeclarationSyntax { Initializer: { } initializer, AccessorList: { } accessors })
                {
                    continue;
                }

                if (accessors.Accessors.Any(accessor => accessor.Body is not null || accessor.ExpressionBody is not null)
                    || !_model.Compilation.ContainsSyntaxTree(initializer.SyntaxTree))
                {
                    return false;
                }

                var initializerOperation = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_model.Compilation, initializer.SyntaxTree).GetOperation(initializer.Value);
                return DeepStack.RunOnSufficientStack(() => IsHardcodedValue(initializerOperation, read));
            }

            return false;
        }

        // "foreach (int size in new[] { 16, 64 }) { if (only is not null && only != size) continue; ... }": the loop walks constants
        // the method lists itself, no other code reads them, and the test passes over the ones a value from outside the loop does not
        // name. Nothing else handles the passed-over constants, so the skip is checked as handled nowhere.
        private bool IsFilteredOwnConstantsSkip(IOperation operation, bool firesWhenConditionFalse)
        {
            if (operation is not IConditionalOperation conditional
                || SkipExitOf(firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue) != SkipExit.Continue
                || InnermostLoopOf(conditional) is not IForEachLoopOperation loop
                || !IsOwnConstantList(loop.Collection, depth: 0))
            {
                return false;
            }

            var reads = conditional.Condition.DescendantsAndSelf().ToList();
            return reads.Any(read => read is ILocalReferenceOperation { Local: var local } && IsLoopVariableValue(local, loop))
                && reads.Any(read => read switch
                {
                    IParameterReferenceOperation => true,
                    ILocalReferenceOperation { Local: var local } => !IsLoopVariableValue(local, loop),
                    _ => false,
                });
        }

        private static ILoopOperation? InnermostLoopOf(IOperation operation)
        {
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation loop)
                {
                    return loop;
                }
            }

            return null;
        }

        private bool IsOwnConstantList(IOperation? collection, int depth)
        {
            switch (ValidityTests.StripConversions(collection))
            {
                case IArrayCreationOperation { Initializer: { ElementValues: { IsEmpty: false } values } }:
                    return values.All(value => value.ConstantValue.HasValue);
                case ICollectionExpressionOperation { Elements: { IsEmpty: false } elements }:
                    return elements.All(element => element.ConstantValue.HasValue);
                case ILocalReferenceOperation { Local: var local } when depth == 0 && _body is not null:
                    var writes = WritesOf(local);
                    // UGG override: UGG7001
                    // Why: the source of the 1 is the use itself: the list is a constant only if its name is read exactly once, the read that is this use; the count is of the local's reads in the body, and a second read could see another value.
                    return writes.Count > 0
                        && writes.All(write => IsOwnConstantList(write.Value, depth + 1))
                        && _body.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Count(read => SymbolEqualityComparer.Default.Equals(read.Local, local)) == 1;
                default:
                    return false;
            }
        }

        private bool IsLoopVariableValue(ILocalSymbol local, IForEachLoopOperation loop) =>
            loop.Locals.Contains(local, SymbolEqualityComparer.Default)
            || (WritesOf(local) is { Count: > 0 } writes
                && writes.All(write => write.Value.DescendantsAndSelf().Any(read =>
                    read is ILocalReferenceOperation { Local: var source } && loop.Locals.Contains(source, SymbolEqualityComparer.Default))));

        private bool BranchMutatesForLoopCounter(IOperation? branch) =>
            branch is not null
            && branch.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(target => target is ILocalReferenceOperation { Local: var local }
                    && _loops.Any(loop => !loop.IsForEach && !loop.IsWhileOrDo && loop.Declares(local))));

        private static bool ConditionHasNonZeroNumericLiteral(IOperation condition) =>
            condition.DescendantsAndSelf().Any(node =>
                node is ILiteralOperation { ConstantValue.HasValue: true } lit
                && ValidityTests.IsNumeric(lit.Type)
                && ConstantReads.CompareNumbers(lit.ConstantValue.Value, 0) != 0);

        private static bool HasBitmaskShiftTest(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(b => b.OperatorKind == BinaryOperatorKind.And && ValidityTests.IsNumeric(b.Type))
            && condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(b => b.OperatorKind is BinaryOperatorKind.LeftShift or BinaryOperatorKind.RightShift or BinaryOperatorKind.UnsignedRightShift);

        private static bool TestsEnumDiscriminator(IOperation condition) =>
            condition.DescendantsAndSelf().Any(node => node switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals } eq =>
                    ValidityTests.StripConversions(eq.LeftOperand)?.Type?.TypeKind == TypeKind.Enum
                    || ValidityTests.StripConversions(eq.RightOperand)?.Type?.TypeKind == TypeKind.Enum,
                IIsPatternOperation isPat => ValidityTests.StripConversions(isPat.Value)?.Type?.TypeKind == TypeKind.Enum,
                _ => false,
            });

        private bool ComparesForLoopCounterWithVariable(IOperation condition) =>
            condition.DescendantsAndSelf().OfType<IBinaryOperation>().Any(eq =>
                eq.OperatorKind == BinaryOperatorKind.Equals
                && ((IsForLoopCounter(eq.LeftOperand) && ValidityTests.StripConversions(eq.RightOperand) is { ConstantValue.HasValue: false })
                    || (IsForLoopCounter(eq.RightOperand) && ValidityTests.StripConversions(eq.LeftOperand) is { ConstantValue.HasValue: false })));

        private bool IsForLoopCounter(IOperation? operand) =>
            ValidityTests.StripConversions(operand) is ILocalReferenceOperation { Local: var local }
            && _loops.Any(loop => !loop.IsForEach && loop.Declares(local));

        private bool HasPriorWriteToBufferParameter(IConditionalOperation conditional) =>
            _body is not null
            && _body.DescendantsAndSelf().OfType<IAssignmentOperation>().Any(assign =>
                assign.Syntax.Span.End <= conditional.Syntax.SpanStart
                && WritesIntoBufferParameter(assign.Target));

        private static bool WritesIntoBufferParameter(IOperation target) =>
            ValidityTests.StripConversions(target) switch
            {
                IArrayElementReferenceOperation { ArrayReference: var arr } => ValidityTests.StripConversions(arr) is IParameterReferenceOperation,
                IPropertyReferenceOperation { Property.IsIndexer: true, Instance: var inst } => ValidityTests.StripConversions(inst) is IParameterReferenceOperation,
                IParameterReferenceOperation { Parameter.RefKind: RefKind.Ref or RefKind.Out } => true,
                { Syntax: PrefixUnaryExpressionSyntax { OperatorToken.RawKind: (int)SyntaxKind.AsteriskToken } } deref => deref.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Any(),
                _ => false,
            };

        private bool IsNullableStringAmbiguousPolarity()
        {
            if (_body is null || _returnType is not { SpecialType: SpecialType.System_String, NullableAnnotation: NullableAnnotation.Annotated })
            {
                return false;
            }

            var hasNullReturn = false;
            var hasNonNullStringReturn = false;
            foreach (var ret in _body.DescendantsAndSelf().OfType<IReturnOperation>())
            {
                if (ret.Kind != OperationKind.Return || ret.ReturnedValue is null)
                {
                    continue;
                }

                var stripped = ValidityTests.StripConversions(ret.ReturnedValue);
                if (ValidityTests.IsNullConstant(stripped) || stripped is IDefaultValueOperation)
                {
                    hasNullReturn = true;
                }
                else if (stripped is { ConstantValue: { HasValue: true, Value: string } })
                {
                    hasNonNullStringReturn = true;
                }
            }

            return hasNullReturn && hasNonNullStringReturn;
        }

        private bool TestsLocalWithStringFallback(IOperation operation)
        {
            if (operation is not IConditionalOperation conditional)
            {
                return false;
            }

            if (TestedNullOperand(conditional.Condition) is not ILocalReferenceOperation { Local: var local })
            {
                return false;
            }

            return WritesOf(local).Any(write => HasNonNullStringConstantArm(write.Value));
        }

        private static bool HasNonNullStringConstantArm(IOperation operation)
        {
            var stripped = ValidityTests.StripConversions(operation);
            return stripped switch
            {
                IConditionalOperation cond => IsNonEmptyStringConstant(cond.WhenTrue) || IsNonEmptyStringConstant(cond.WhenFalse),
                ICoalesceOperation coalesce => IsNonEmptyStringConstant(coalesce.WhenNull),
                _ => false,
            };
        }

        private static bool IsNonEmptyStringConstant(IOperation? operation) =>
            ValidityTests.StripConversions(operation) is { ConstantValue: { HasValue: true, Value: string { Length: > 0 } } };

        private static IOperation? TestedNullOperand(IOperation condition)
        {
            var stripped = ValidityTests.StripConversions(condition);
            IOperation? operand = stripped switch
            {
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } binary when ValidityTests.IsNullConstant(binary.RightOperand) => binary.LeftOperand,
                IBinaryOperation { OperatorKind: BinaryOperatorKind.Equals } binary when ValidityTests.IsNullConstant(binary.LeftOperand) => binary.RightOperand,
                IIsPatternOperation { Pattern: IConstantPatternOperation constant } isPattern when ValidityTests.IsNullConstant(constant.Value) => isPattern.Value,
                _ => null,
            };
            return ValidityTests.StripConversions(operand);
        }

        private bool IsFieldLazyCreation(IConditionalOperation conditional)
        {
            if (TestedNullOperand(conditional.Condition) is not { } tested)
            {
                return false;
            }

            IFieldSymbol? targetField = null;
            if (tested is IFieldReferenceOperation fieldRef)
            {
                targetField = fieldRef.Field;
            }
            else if (tested is ILocalReferenceOperation { Local: var local })
            {
                var priorWrites = WritesOf(local)
                    .Where(write => write.Operation.Syntax.Span.End <= conditional.Syntax.SpanStart)
                    .ToList();
                if (priorWrites.Count == 0)
                {
                    return false;
                }

                foreach (var (_, value) in priorWrites)
                {
                    if (ValidityTests.StripConversions(value) is not IFieldReferenceOperation sourceField)
                    {
                        return false;
                    }

                    if (targetField is null)
                    {
                        targetField = sourceField.Field;
                    }
                    else if (!SymbolEqualityComparer.Default.Equals(targetField, sourceField.Field))
                    {
                        return false;
                    }
                }
            }

            if (targetField is null)
            {
                return false;
            }

            return conditional.WhenTrue.DescendantsAndSelf().OfType<ISimpleAssignmentOperation>().Any(assignment =>
                ValidityTests.StripConversions(assignment.Target) is IFieldReferenceOperation writtenField
                && SymbolEqualityComparer.Default.Equals(writtenField.Field, targetField)
                && IsCreationOrNonNullFactory(assignment.Value));
        }

        private static bool IsCreationOrNonNullFactory(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value);
            return stripped is IObjectCreationOperation
                or IArrayCreationOperation
                or ICollectionExpressionOperation
                or IInvocationOperation;
        }

        private static bool IsFieldTeardown(IConditionalOperation conditional)
        {
            // UGG override: UGG7001
            // Why: the source of the 2 is the shape of a teardown: a reset plus the statement it guards, so two statements are the least such a block has; the count is Operations.Length of the block.
            if (conditional.WhenTrue is not IBlockOperation { Operations.Length: >= 2 } block)
            {
                return false;
            }

            var after = StatementsAfter(conditional);
            var sawFieldReset = false;
            foreach (var node in block.DescendantsAndSelf())
            {
                foreach (ISymbol written in WrittenSymbolsOfMutation(node))
                {
                    if (written is not IFieldSymbol
                        || node is not ISimpleAssignmentOperation simple
                        || !IsZeroNullOrDefaultReset(simple.Value)
                        || after.Any(op => ReadsSymbol(op, written)))
                    {
                        return false;
                    }

                    sawFieldReset = true;
                }
            }

            return sawFieldReset;
        }

        private static System.Collections.Generic.IEnumerable<ISymbol> WrittenSymbolsOfMutation(IOperation node) =>
            WriteTargets.TargetsOf(node).Select(static target => SymbolOfWrittenTarget(target)).OfType<ISymbol>();

        private static ISymbol? SymbolOfWrittenTarget(IOperation target) =>
            target is IPropertyReferenceOperation writtenProperty
                ? writtenProperty.Property
                : SymbolOf(target is IDeclarationExpressionOperation declaration ? declaration.Expression : target);

        private static bool IsZeroNullOrDefaultReset(IOperation value)
        {
            var stripped = ValidityTests.StripConversions(value);
            if (stripped is null)
            {
                return false;
            }

            if (stripped is IDefaultValueOperation || ValidityTests.IsNullConstant(stripped) || ConstantReads.IsFalse(stripped))
            {
                return true;
            }

            return stripped.ConstantValue.HasValue && ConstantReads.CompareNumbers(stripped.ConstantValue.Value, 0) == 0;
        }

        private enum OutReturnKind
        {
            None,
            AllComputedFromInput,
            HasConstantOrNonInput,
        }

        private bool IsComputedOutParameterReturn(IOperation operation, bool firesWhenConditionFalse) =>
            TryClassifyOutParameterReturn(operation, firesWhenConditionFalse) == OutReturnKind.AllComputedFromInput;

        private bool IsConstantOutParameterReturn(IOperation operation, bool firesWhenConditionFalse) =>
            TryClassifyOutParameterReturn(operation, firesWhenConditionFalse) == OutReturnKind.HasConstantOrNonInput;

        private OutReturnKind TryClassifyOutParameterReturn(IOperation operation, bool firesWhenConditionFalse)
        {
            if (_containing is not IMethodSymbol { ReturnsVoid: true } method
                || !method.Parameters.Any(p => p.RefKind == RefKind.Out)
                || operation is not IConditionalOperation conditional)
            {
                return OutReturnKind.None;
            }

            var branch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (branch is null || SkipExitOf(branch) != SkipExit.Return)
            {
                return OutReturnKind.None;
            }

            var outAssignments = branch.DescendantsAndSelf()
                .OfType<ISimpleAssignmentOperation>()
                .Where(assignment => ValidityTests.StripConversions(assignment.Target) is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out })
                .ToList();
            if (outAssignments.Count == 0)
            {
                return OutReturnKind.None;
            }

            return outAssignments.All(a =>
                string.Equals(SiteColumnRules.Classify(a.Value), "computed", StringComparison.Ordinal)
                && ReadsInput(a.Value, depth: 0, allowCap: false))
                ? OutReturnKind.AllComputedFromInput
                : OutReturnKind.HasConstantOrNonInput;
        }

        private static ImmutableArray<LoopContext> AddWhileOrDoContext(ImmutableArray<LoopContext> loops, IOperation? condition, IOperation body)
        {
            if (condition is null)
            {
                return loops;
            }

            var conditionLocals = condition.DescendantsAndSelf()
                .Select(op => op switch
                {
                    ILocalReferenceOperation r => r.Local,
                    IDeclarationPatternOperation { DeclaredSymbol: ILocalSymbol d } => d,
                    IRecursivePatternOperation { DeclaredSymbol: ILocalSymbol d } => d,
                    IVariableDeclaratorOperation v => v.Symbol,
                    _ => null,
                })
                .Distinct(SymbolEqualityComparer.Default)
                .OfType<ILocalSymbol>()
                .ToList();
            var advanced = conditionLocals
                .Where(local => IsDeclaredIn(condition, local) || IsMutatedIn(condition, local) || IsMutatedIn(body, local))
                .ToList();
            if (advanced.Count == 0)
            {
                return loops;
            }

            var indexLocals = advanced.Where(l => ValidityTests.IsNumeric(l.Type)).ToImmutableArray();
            var cursorLocals = advanced.Where(l => !ValidityTests.IsNumeric(l.Type)).ToImmutableArray();
            var result = loops;
            if (!indexLocals.IsEmpty)
            {
                result = result.Add(new LoopContext(indexLocals, isForEach: false, condition, isWhileOrDo: true));
            }

            if (!cursorLocals.IsEmpty)
            {
                result = result.Add(new LoopContext(cursorLocals, isForEach: true, condition, isWhileOrDo: true));
            }

            return result;
        }

        private static bool IsDeclaredIn(IOperation root, ILocalSymbol local) =>
            root.DescendantsAndSelf().Any(op => op switch
            {
                IDeclarationPatternOperation { DeclaredSymbol: ILocalSymbol d } => SymbolEqualityComparer.Default.Equals(d, local),
                IRecursivePatternOperation { DeclaredSymbol: ILocalSymbol d } => SymbolEqualityComparer.Default.Equals(d, local),
                IVariableDeclaratorOperation v => SymbolEqualityComparer.Default.Equals(v.Symbol, local),
                _ => false,
            });

        private static bool IsMutatedIn(IOperation root, ILocalSymbol local) =>
            root.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(written => written is ILocalReferenceOperation { Local: var target }
                    && SymbolEqualityComparer.Default.Equals(target, local)));

        private static IOperation? ExitingBranchOf(IConditionalOperation conditional, bool firesWhenConditionFalse) =>
            firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;

        private bool BranchDestroysFieldReadInRegion(IOperation operation, bool firesWhenConditionFalse, System.Collections.Generic.List<IOperation> region)
        {
            if (operation is not IConditionalOperation conditional || ExitingBranchOf(conditional, firesWhenConditionFalse) is not { } branch)
            {
                return false;
            }

            var readFields = region
                .SelectMany(r => r.DescendantsAndSelf().OfType<IFieldReferenceOperation>())
                .Select(f => f.Field)
                .Distinct(SymbolEqualityComparer.Default)
                .OfType<IFieldSymbol>()
                .ToList();
            return readFields.Any(field => branch.DescendantsAndSelf().Any(node => DestroysField(node, field)));
        }

        private enum PreExitCoverage
        {
            NotCovered,
            Covered,
            Uncertain,
        }

        private bool PreExitCoversAllBypassedOutputs(IConditionalOperation conditional, IOperation? exitingBranch) =>
            EvaluatePreExitFastPath(conditional, exitingBranch) == PreExitCoverage.Covered;

        private bool IsUncertainPreExitFastPath(IOperation operation, bool firesWhenConditionFalse)
        {
            if (operation is not IConditionalOperation conditional
                || ValidityTests.HoldsValidityTest(conditional.Condition, (call, negated) => IsMemoLookup(conditional, call, negated)))
            {
                return false;
            }

            var branch = firesWhenConditionFalse ? conditional.WhenFalse : conditional.WhenTrue;
            return EvaluatePreExitFastPath(conditional, branch) == PreExitCoverage.Uncertain;
        }

        private PreExitCoverage EvaluatePreExitFastPath(IConditionalOperation conditional, IOperation? exitingBranch)
        {
            var preExit = PreExitStatements(exitingBranch);
            if (!preExit.Any(stmt => !IsLoggingStatement(stmt) && ReadsInput(stmt, depth: 0, allowCap: false)))
            {
                return PreExitCoverage.NotCovered;
            }

            if (IsConstantOutParameterReturn(conditional, !ReferenceEquals(exitingBranch, conditional.WhenTrue)))
            {
                return PreExitCoverage.NotCovered;
            }

            var bypassed = BypassedRegionOf(conditional);
            var bypassedTargets = CollectOutputTargets(bypassed);
            if (bypassedTargets.Count > 0)
            {
                var preExitTargets = CollectOutputTargets(preExit);
                if (bypassedTargets.All(t => preExitTargets.Contains(t)))
                {
                    return PreExitCoverage.Covered;
                }

                return preExit.Any(HasNonLoggingCallWithInput) ? PreExitCoverage.Uncertain : PreExitCoverage.NotCovered;
            }

            return preExit.Any(HasNonLoggingCallWithInput) ? PreExitCoverage.Uncertain : PreExitCoverage.NotCovered;
        }

        private bool HasNonLoggingCallWithInput(IOperation statement) =>
            !IsLoggingStatement(statement)
            && statement.DescendantsAndSelf().OfType<IInvocationOperation>().Any(call =>
                _symbolFacts?.IsPure(call.TargetMethod) != true
                && ((call.Instance is not null && ReadsInput(call.Instance, depth: 0, allowCap: false))
                    || call.Arguments.Any(arg => ReadsInput(arg.Value, depth: 0, allowCap: false))));

        private static System.Collections.Generic.HashSet<ISymbol> CollectOutputTargets(System.Collections.Generic.IEnumerable<IOperation> statements)
        {
            var targets = new System.Collections.Generic.HashSet<ISymbol>(SymbolEqualityComparer.Default);
            foreach (var stmt in statements)
            {
                foreach (var node in stmt.DescendantsAndSelf())
                {
                    switch (node)
                    {
                        case IAssignmentOperation assign:
                            AddOutputTargetSymbol(targets, assign.Target);
                            break;
                        case IIncrementOrDecrementOperation inc:
                            AddOutputTargetSymbol(targets, inc.Target);
                            break;
                        case IInvocationOperation call:
                            CollectInvocationOutputTargets(targets, call);
                            break;
                        default:
                            break;
                    }
                }
            }

            return targets;
        }

        private static void CollectInvocationOutputTargets(System.Collections.Generic.HashSet<ISymbol> targets, IInvocationOperation call)
        {
            foreach (var arg in call.Arguments)
            {
                if (arg.Parameter is { RefKind: RefKind.Out or RefKind.Ref } || IsMutableBufferParameterExpression(arg.Value))
                {
                    AddOutputTargetSymbol(targets, arg.Value);
                }
            }

            if (call.Instance is not null && IsMutableBufferParameterExpression(call.Instance))
            {
                AddOutputTargetSymbol(targets, call.Instance);
            }
        }

        private static bool IsMutableBufferParameterExpression(IOperation operation)
        {
            var param = operation.DescendantsAndSelf().OfType<IParameterReferenceOperation>().Select(p => p.Parameter).FirstOrDefault();
            if (param is null)
            {
                return false;
            }

            // A writable buffer: an array, a pointer, Span<T> or Memory<T>, or an ICollection<T> whose Add is public API. A read-only wrapper
            // (ReadOnlyCollection<T>, ReadOnlyDictionary<,>) implements ICollection<T>.Add explicitly and so offers no write.
            var compilation = operation.SemanticModel?.Compilation;
            return compilation is not null
                && (param.Type is IArrayTypeSymbol or IPointerTypeSymbol
                || WellKnown.IsSdkType(compilation, param.Type, "System.Span`1")
                || WellKnown.IsSdkType(compilation, param.Type, "System.Memory`1")
                || param.Type.AllInterfaces.Any(contract => WellKnown.IsSdkType(compilation, contract, "System.Collections.Generic.ICollection`1")
                    && (param.Type.TypeKind == TypeKind.Interface
                        || contract.GetMembers("Add").OfType<IMethodSymbol>().Any(member => param.Type.FindImplementationForInterfaceMember(member) is IMethodSymbol { ExplicitInterfaceImplementations.Length: 0 }))));
        }

        private static void AddOutputTargetSymbol(System.Collections.Generic.HashSet<ISymbol> targets, IOperation target)
        {
            var stripped = ValidityTests.StripConversions(target);
            switch (stripped)
            {
                case IParameterReferenceOperation param when param.Parameter.RefKind is RefKind.Out or RefKind.Ref || IsMutableBufferParameterExpression(param):
                    targets.Add(param.Parameter);
                    break;
                case IFieldReferenceOperation field:
                    targets.Add(field.Field);
                    break;
                case IArrayElementReferenceOperation arr:
                    AddOutputTargetSymbol(targets, arr.ArrayReference);
                    break;
                case IPropertyReferenceOperation { Property.IsIndexer: true, Instance: { } inst }:
                    AddOutputTargetSymbol(targets, inst);
                    break;
                case IInvocationOperation { Instance: { } inst }:
                    AddOutputTargetSymbol(targets, inst);
                    break;
                default:
                    foreach (var p in target.DescendantsAndSelf().OfType<IParameterReferenceOperation>())
                    {
                        if (p.Parameter.RefKind is RefKind.Out or RefKind.Ref || IsMutableBufferParameterExpression(p))
                        {
                            targets.Add(p.Parameter);
                        }
                    }

                    break;
            }
        }

        private static ImmutableArray<IOperation> PreExitStatements(IOperation? branch)
        {
            // UGG override: UGG7001
            // Why: the source of the 1 is the exit itself: the last statement of the block is the exit, so there are statements before it only when the block has more than one; the count is Operations.Length of the block.
            if (branch is not IBlockOperation block || block.Operations.Length <= 1)
            {
                return ImmutableArray<IOperation>.Empty;
            }

            return block.Operations.RemoveAt(block.Operations.Length - 1);
        }

        // A loop that asks whether some element passes a test: the match returns a constant at once and the statement after the loop returns the other
        // constant. Nothing is dropped; the early return is the answer itself (owner, 15 Dec about 16:08Z: a skip on the method's own defining test is no finding).
        private static bool IsExistenceAnswer(IConditionalOperation conditional, IOperation dropBranch)
        {
            var matched = ReturnedConstant(dropBranch);
            if (!matched.HasValue
                || EnclosingLoop(conditional) is not { } loop
                || loop.Syntax.Parent is not BlockSyntax block
                || loop.SemanticModel is not { } model)
            {
                return false;
            }

            var seenLoop = false;
            foreach (var statement in block.Statements)
            {
                if (seenLoop)
                {
                    return statement is ReturnStatementSyntax { Expression: { } expression }
                        && model.GetConstantValue(expression) is { HasValue: true } other
                        && !object.Equals(other.Value, matched.Value);
                }

                seenLoop = ReferenceEquals(statement, loop.Syntax);
            }

            return false;
        }

        private static Optional<object?> ReturnedConstant(IOperation branch) =>
            branch.DescendantsAndSelf().OfType<IReturnOperation>().Select(returned => returned.ReturnedValue).OfType<IOperation>().Select(value => value.ConstantValue).FirstOrDefault(constant => constant.HasValue);

        // A loop that builds the method's answer from the elements that pass a test: `if (!passes) continue;` then an Add to a collection that the method returns.
        // The test selects what the answer is made of; the elements it passes over are not the method's input (owner, 15 Dec about 16:08Z and 14:29:29Z).
        private static bool IsFilterOfTheAnswer(IConditionalOperation conditional, IOperation dropBranch)
        {
            if (LastBranchOperation(dropBranch) is not { BranchKind: BranchKind.Continue } || EnclosingLoop(conditional) is not { } loop)
            {
                return false;
            }

            IOperation top = conditional;
            while (top.Parent is { } up)
            {
                top = up;
            }

            var built = loop.Body.DescendantsAndSelf().OfType<IInvocationOperation>()
                .Where(CollectionStores.IsStore)
                .Select(call => call.Instance is ILocalReferenceOperation reference ? reference.Local : null)
                .Where(local => local is not null && !local.DeclaringSyntaxReferences.Any(reference => loop.Syntax.Span.Contains(reference.Span)))
                .ToList();
            return built.Any(local => top.DescendantsAndSelf().OfType<IReturnOperation>()
                .Any(returned => returned.ReturnedValue is { } value
                    && value.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(read => SymbolEqualityComparer.Default.Equals(read.Local, local))));
        }

        private static ILoopOperation? EnclosingLoop(IOperation operation)
        {
            for (var current = operation.Parent; current is not null; current = current.Parent)
            {
                if (current is ILoopOperation loop)
                {
                    return loop;
                }

                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }
            }

            return null;
        }

        private static bool IsSearchResultBreak(IConditionalOperation conditional, bool divertsWhenFalse, ImmutableArray<LoopContext> loops)
        {
            var branch = divertsWhenFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (branch is null || LastBranchOperation(branch) is not { BranchKind: BranchKind.Break } || EnclosingLoopOfBreak(conditional) is not { } enclosingLoop)
            {
                return false;
            }

            if (WritesOutOrRefOnlyInBranch(branch, enclosingLoop))
            {
                return true;
            }

            var afterLoop = StatementsAfter(enclosingLoop);
            if (afterLoop.IsEmpty)
            {
                return false;
            }

            var declaredInsideLoop = DeclaredLocalsInLoop(enclosingLoop, loops);
            return WritesOuterLocalOnlyInBranchReadAfter(branch, enclosingLoop, declaredInsideLoop, afterLoop);
        }

        private static bool IsAccumulatorOrMultiWriteLoopBreak(IOperation operation, bool divertsWhenFalse, ImmutableArray<LoopContext> loops)
        {
            if (operation is not IConditionalOperation conditional)
            {
                return false;
            }

            var branch = divertsWhenFalse ? conditional.WhenFalse : conditional.WhenTrue;
            if (branch is null || LastBranchOperation(branch) is not { BranchKind: BranchKind.Break } || EnclosingLoopOfBreak(conditional) is not { } enclosingLoop)
            {
                return false;
            }

            if (WritesOutOrRefParameter(branch) && !WritesOutOrRefOnlyInBranch(branch, enclosingLoop))
            {
                return true;
            }

            var afterLoop = StatementsAfter(enclosingLoop);
            if (afterLoop.IsEmpty)
            {
                return false;
            }

            var declaredInsideLoop = DeclaredLocalsInLoop(enclosingLoop, loops);
            return (WritesOuterLocalReadAfter(branch, declaredInsideLoop, afterLoop) && !WritesOuterLocalOnlyInBranchReadAfter(branch, enclosingLoop, declaredInsideLoop, afterLoop))
                || ReadsUpdatedOuterAccumulatorReadAfter(conditional, enclosingLoop, declaredInsideLoop, afterLoop);
        }

        private static bool WritesOutOrRefOnlyInBranch(IOperation branch, ILoopOperation enclosingLoop) =>
            branch.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(target => target is IParameterReferenceOperation { Parameter: { RefKind: RefKind.Out or RefKind.Ref } param }
                    && IsWrittenOnlyInsideBranch(enclosingLoop.Body, branch, param)));

        private static bool WritesOuterLocalOnlyInBranchReadAfter(
            IOperation branch,
            ILoopOperation enclosingLoop,
            System.Collections.Generic.HashSet<ILocalSymbol> declaredInsideLoop,
            ImmutableArray<IOperation> afterLoop) =>
            branch.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(target => target is ILocalReferenceOperation { Local: var flag }
                    && !declaredInsideLoop.Contains(flag)
                    && afterLoop.Any(stmt => ReadsSymbol(stmt, flag))
                    && IsWrittenOnlyInsideBranch(enclosingLoop.Body, branch, flag)));

        private static bool IsWrittenOnlyInsideBranch(IOperation loopBody, IOperation branch, ISymbol symbol) =>
            !loopBody.DescendantsAndSelf().Any(node =>
                !IsDescendantOrSelf(node, branch)
                && WriteTargetsOf(node).Any(target => ReferencedSymbol(target) is { } written
                    && SymbolEqualityComparer.Default.Equals(written, symbol)));

        private static bool IsDescendantOrSelf(IOperation candidate, IOperation ancestor)
        {
            for (var cur = candidate; cur is not null; cur = cur.Parent)
            {
                if (ReferenceEquals(cur, ancestor))
                {
                    return true;
                }
            }

            return false;
        }

        private static System.Collections.Generic.HashSet<ILocalSymbol> DeclaredLocalsInLoop(ILoopOperation enclosingLoop, ImmutableArray<LoopContext> loops)
        {
            var set = new System.Collections.Generic.HashSet<ILocalSymbol>(
                enclosingLoop.DescendantsAndSelf().OfType<IVariableDeclaratorOperation>().Select(d => d.Symbol),
                SymbolEqualityComparer.Default);
            if (!loops.IsEmpty)
            {
                foreach (var local in loops[loops.Length - 1].Locals)
                {
                    set.Add(local);
                }
            }

            return set;
        }

        private static bool WritesOutOrRefParameter(IOperation branch) =>
            branch.DescendantsAndSelf().Any(node => WriteTargetsOf(node).Any(static target => target is IParameterReferenceOperation { Parameter.RefKind: RefKind.Out or RefKind.Ref }));

        private static bool WritesOuterLocalReadAfter(
            IOperation branch,
            System.Collections.Generic.HashSet<ILocalSymbol> declaredInsideLoop,
            ImmutableArray<IOperation> afterLoop) =>
            branch.DescendantsAndSelf().Any(node =>
                WriteTargetsOf(node).Any(target => target is ILocalReferenceOperation { Local: var flag }
                    && !declaredInsideLoop.Contains(flag)
                    && afterLoop.Any(stmt => ReadsSymbol(stmt, flag))));

        private static bool ReadsUpdatedOuterAccumulatorReadAfter(
            IConditionalOperation conditional,
            ILoopOperation enclosingLoop,
            System.Collections.Generic.HashSet<ILocalSymbol> declaredInsideLoop,
            ImmutableArray<IOperation> afterLoop) =>
            !ConditionHasNonZeroNumericLiteral(conditional.Condition)
            && conditional.Condition.DescendantsAndSelf().OfType<ILocalReferenceOperation>().Any(localRef =>
                !declaredInsideLoop.Contains(localRef.Local)
                && enclosingLoop.Body.DescendantsAndSelf().Any(node =>
                    node.Syntax.Span.End <= conditional.Syntax.SpanStart
                    && WriteTargetsOf(node).Any(target => target is ILocalReferenceOperation { Local: var written }
                        && SymbolEqualityComparer.Default.Equals(written, localRef.Local)))
                && afterLoop.Any(stmt => ReadsSymbol(stmt, localRef.Local)));

        private static System.Collections.Generic.IEnumerable<IOperation> WriteTargetsOf(IOperation node) =>
            WriteTargets.TargetsOf(node).Select(static target => ValidityTests.StripConversions(target)).OfType<IOperation>();

        private static ILoopOperation? EnclosingLoopOfBreak(IConditionalOperation conditional)
        {
            for (var parent = conditional.Parent; parent is not null; parent = parent.Parent)
            {
                if (parent is ISwitchOperation or IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return null;
                }

                if (parent is ILoopOperation loop)
                {
                    return loop;
                }
            }

            return null;
        }

        private static IBranchOperation? LastBranchOperation(IOperation branch) => branch switch
        {
            IBlockOperation block => block.Operations.IsEmpty ? null : LastBranchOperation(block.Operations[block.Operations.Length - 1]),
            IBranchOperation branchOp => branchOp,
            _ => null,
        };

        private (IOperation Statement, ExitInfo Exit)? TryFindUnconditionalThrowAfter(ImmutableArray<IOperation> statementsAfter)
        {
            foreach (var statement in statementsAfter)
            {
                if (AlwaysThrows(statement, out var exceptionType))
                {
                    return (statement, new ExitInfo(GuardKind.Refuse, exceptionType));
                }

                if (MayExitWithoutThrowing(statement))
                {
                    return null;
                }
            }

            return null;
        }

        private bool AlwaysThrows(IOperation? operation, out ITypeSymbol? exceptionType) =>
            AlwaysThrows(operation, new System.Collections.Generic.Dictionary<IMethodSymbol, (bool Throws, ITypeSymbol? Type)>(SymbolEqualityComparer.Default), out exceptionType);

        private bool AlwaysThrows(
            IOperation? operation,
            System.Collections.Generic.Dictionary<IMethodSymbol, (bool Throws, ITypeSymbol? Type)> followed,
            out ITypeSymbol? exceptionType)
        {
            exceptionType = null;
            switch (operation)
            {
                case IExpressionStatementOperation exprStmt:
                    return AlwaysThrows(exprStmt.Operation, followed, out exceptionType);
                case IThrowOperation thrown:
                    exceptionType = ThrownType(thrown);
                    return true;
                case IBlockOperation block:
                    foreach (var stmt in block.Operations)
                    {
                        if (AlwaysThrows(stmt, followed, out exceptionType))
                        {
                            return true;
                        }

                        if (MayExitWithoutThrowing(stmt))
                        {
                            return false;
                        }
                    }

                    return false;
                case IConditionalOperation conditional when conditional.WhenFalse is not null:
                    if (AlwaysThrows(conditional.WhenTrue, followed, out var thenType) && AlwaysThrows(conditional.WhenFalse, followed, out var elseType))
                    {
                        exceptionType = SymbolEqualityComparer.Default.Equals(thenType, elseType) ? thenType : null;
                        return true;
                    }

                    return false;
                case IInvocationOperation invocation:
                    var method = invocation.TargetMethod;
                    if (IsDoesNotReturn(invocation))
                    {
                        TryInspectHelperThrowType(method, out exceptionType);
                        return true;
                    }

                    return HelperAlwaysThrows(method, followed, out exceptionType);
                default:
                    return false;
            }
        }

        // Each helper is followed once. One met again before it is answered calls itself, and that call alone doesn't throw.
        private bool HelperAlwaysThrows(
            IMethodSymbol method,
            System.Collections.Generic.Dictionary<IMethodSymbol, (bool Throws, ITypeSymbol? Type)> followed,
            out ITypeSymbol? exceptionType)
        {
            if (followed.TryGetValue(method.OriginalDefinition, out var known))
            {
                exceptionType = known.Type;
                return known.Throws;
            }

            followed[method.OriginalDefinition] = (Throws: false, Type: null);
            ITypeSymbol? thrown = null;

            // UGG override: UGG4003
            // Why: TryGetCompilationMethodBody sets body only on its path to `return true;` (`body = op switch { ..., _ => op }` after `if (op is null) return false;`), and the `&&` reaches the `!` only after a true.
            var throws = TryGetCompilationMethodBody(method, out var helperBody)
                && !ContainsNormalReturn(helperBody!)
                && DeepStack.RunOnSufficientStack(() => AlwaysThrows(helperBody, followed, out thrown));
            followed[method.OriginalDefinition] = (throws, thrown);
            exceptionType = thrown;
            return throws;
        }

        private bool TryInspectHelperThrowType(IMethodSymbol method, out ITypeSymbol? exceptionType)
        {
            exceptionType = null;
            if (!TryGetCompilationMethodBody(method, out var body) || body is null)
            {
                return false;
            }

            var thrownTypes = body.DescendantsAndSelf()
                .OfType<IThrowOperation>()
                .Select(ThrownType)
                .Where(t => t is not null)
                .Distinct(SymbolEqualityComparer.Default)
                .ToList();
            // UGG override: UGG7001
            // Why: the source of the 1 is uniqueness: a throw helper identifies a single exception type only when all throw statements in its body throw that one distinct exception type.
            if (thrownTypes is [var thrownType])
            {
                exceptionType = thrownType as ITypeSymbol;
                return true;
            }

            return false;
        }

        // A bool that is the same in the whole compilation: a static readonly field or static get-only auto-property that nothing writes after its
        // initialiser and that no reflection route in the analysed code can reach (FixedMembers, the same fact the reason traces use, not a second one).
        // Its value is then its initialiser's. Null when the member is not fixed.
        private bool? ConstantBoolOf(ISymbol symbol)
        {
            if (symbol is not (IPropertySymbol { Type.SpecialType: SpecialType.System_Boolean } or IFieldSymbol { Type.SpecialType: SpecialType.System_Boolean })
                || !FixedMembers.IsFixed(_model.Compilation, symbol))
            {
                return null;
            }

            foreach (var reference in symbol.DeclarationsIn(_model.Compilation))
            {
                ExpressionSyntax? initializer;
                switch (reference.GetSyntax())
                {
                    case PropertyDeclarationSyntax property:
                        initializer = property.Initializer?.Value;
                        break;
                    case VariableDeclaratorSyntax declarator:
                        initializer = declarator.Initializer?.Value;
                        break;
                    default:
                        continue;
                }

                if (initializer is not null
                    && _model.Compilation.ContainsSyntaxTree(initializer.SyntaxTree)
                    && UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_model.Compilation, initializer.SyntaxTree).GetConstantValue(initializer) is { HasValue: true, Value: bool value })
                {
                    return value;
                }
            }

            return null;
        }

        private IOperation? CalleeBodyOf(IMethodSymbol method) => TryGetCompilationMethodBody(method, out var body) ? body : null;

        private bool TryGetCompilationMethodBody(IMethodSymbol method, out IOperation? body)
        {
            body = null;
            var definition = method.OriginalDefinition;
            if (definition.IsAbstract
                || definition.IsVirtual
                || (definition.IsOverride && !definition.IsSealed)
                || definition.ContainingType?.TypeKind == TypeKind.Interface
                || !SymbolEqualityComparer.Default.Equals(definition.ContainingAssembly, _model.Compilation.Assembly)
                || definition.DeclarationsIn(_model.Compilation).IsEmpty)
            {
                return false;
            }

            var syntax = definition.DeclarationsIn(_model.Compilation)[0].GetSyntax();
            if (!_model.Compilation.ContainsSyntaxTree(syntax.SyntaxTree))
            {
                return false;
            }

            var op = UnnecessaryGuardGuard.Analysis.CompilationModels.Of(_model.Compilation, syntax.SyntaxTree).GetOperation(syntax);
            if (op is null)
            {
                return false;
            }

            body = op switch
            {
                IMethodBodyOperation { BlockBody: { } blockBody } => blockBody,
                IMethodBodyOperation { ExpressionBody: { } exprBody } => exprBody,
                ILocalFunctionOperation { Body: { } localBody } => localBody,
                _ => op,
            };
            return true;
        }

        private static bool ContainsNormalReturn(IOperation root) =>
            root.DescendantsAndSelf()
                .Where(node => !IsInsideNestedFunction(node, root))
                .OfType<IReturnOperation>()
                .Any(ret => ret.Kind == OperationKind.Return);

        private static bool MayExitWithoutThrowing(IOperation statement) =>
            statement.DescendantsAndSelf()
                .Where(node => !IsInsideNestedFunction(node, statement))
                .Any(node => node is IReturnOperation or IBranchOperation || (node is ITryOperation tryOp && !tryOp.Catches.IsEmpty));

        private static bool IsInsideNestedFunction(IOperation node, IOperation root)
        {
            for (var current = node; current is not null && !ReferenceEquals(current, root); current = current.Parent)
            {
                if (current is IAnonymousFunctionOperation or ILocalFunctionOperation)
                {
                    return true;
                }
            }

            return false;
        }
    }
}
