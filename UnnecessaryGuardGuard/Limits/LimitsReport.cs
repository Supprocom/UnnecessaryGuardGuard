using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Diagnostics;
using Microsoft.CodeAnalysis.Operations;
using UnnecessaryGuardGuard.Analysis;
using UnnecessaryGuardGuard.Guards;
using UnnecessaryGuardGuard.Facts.CrossMethod;

namespace UnnecessaryGuardGuard.Limits
{
    /// <summary>
    /// The end of the compilation (spec 20.5): now that every member has been seen, the configuration types and the limit
    /// properties are known, and the collected sites become UGG7001 to UGG7004 with their sibling lists.
    /// </summary>
    internal sealed class LimitsReport
    {
        private const string ConfiguredWithoutTraceMessage =
            "This limit comes from configuration, but nothing says when it's reached. Consider logging or throwing there.";

        private const string TracedWithoutConfigurationMessage =
            "This limit is logged or throws, but its number is written in the code. Consider taking it from configuration.";

        private readonly CompilationAnalysisContext _context;
        private readonly UggCompilationState _state;
        private readonly LimitsStore _store;
        private readonly Dictionary<(SyntaxTree? Tree, int Start, string Id), bool> _covered = new();
        private readonly List<Location> _tracedLiteralLocations = new();
        private HashSet<IPropertySymbol> _limitProperties = new(SymbolEqualityComparer.Default);
        private readonly IdentityUse _identityUse;
        private readonly BoundUse _boundUse;
        private readonly HashSet<ISymbol> _declaredBound = new(SymbolEqualityComparer.Default);
        private HashSet<(IParameterSymbol Parameter, long Value)> _dotNetParameters = new(DotNetMeaning.ParameterValueComparer.Instance);
        private readonly LimitResolver _resolver;
        private readonly TracedLimits _traced;

        public LimitsReport(CompilationAnalysisContext context, UggCompilationState state, LimitsStore store)
        {
            _context = context;
            _state = state;
            _store = store;
            _traced = new TracedLimits(state, store);
            var configurationTypes = ConfigurationTypes.Resolve(state.Compilation, store.Loaders, store.GenericCalls);
            state.ConfigurationTypes = configurationTypes;
            state.ProvenConfigurationTypes = ConfigurationTypes.Resolve(state.Compilation, store.Loaders, store.GenericCalls, provenOnly: true);
            _resolver = new LimitResolver(state, store, configurationTypes);
            _identityUse = new IdentityUse(state.Compilation, state.GetSemanticModel);
            _boundUse = new BoundUse(state.Compilation, state.GetSemanticModel, IsInsideClassOneFinding);
        }

        private bool IsInsideClassOneFinding(Location location)
        {
            if (_state.IsInsideClassOnePart(location))
            {
                return true;
            }

            if (location.SourceTree is { } tree)
            {
                var enclosingIf = tree.GetRoot().FindNode(location.SourceSpan).AncestorsAndSelf().OfType<IfStatementSyntax>().FirstOrDefault();
                if (enclosingIf is not null && enclosingIf.Condition.Span.Contains(location.SourceSpan))
                {
                    var headerSpan = Microsoft.CodeAnalysis.Text.TextSpan.FromBounds(enclosingIf.IfKeyword.SpanStart, enclosingIf.CloseParenToken.Span.End);
                    if (_state.IsClassOneGuard(Location.Create(tree, headerSpan)))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public void Run()
        {
            foreach (var declared in _store.DeclaredConstants.Select(site => site.Symbol))
            {
                if (declared is IFieldSymbol { IsConst: true } or ILocalSymbol { IsConst: true }
                    && _boundUse.Of(declared) == BoundKind.Bound)
                {
                    _declaredBound.Add(declared.OriginalDefinition);
                }
            }

            _limitProperties = new HashSet<IPropertySymbol>(_store.ReachedValues.SelectMany(value => _resolver.ReachedBy(value)), SymbolEqualityComparer.Default);
            _dotNetParameters = DotNetMeaning.ResolveDotNetDefinedParameters(_store);

            var narrowings = new List<(IPropertySymbol Property, Location At, string Text, string How, Location? Guard, IOperation? Origin)>();
            RecursionDepthBounds();
            MemberDepthBounds();
            LiteralBounds(narrowings);
            LiteralsPassedThroughParameters();
            foreach (var site in _store.Narrowings.Where(site => Resolved(site.PendingFields)))
            {
                if (LimitOf(site.From) is { } property)
                {
                    narrowings.Add((property, site.At, site.Text, site.How, site.GuardLocation, site.Origin));
                }
                else if (string.Equals(site.How, "?? fallback", StringComparison.Ordinal)
                    && site.Origin is { } fallbackOrigin
                    && !IsReportedAtDeclaration(fallbackOrigin)
                    && !(Literals.IsZero(fallbackOrigin) && ValidityTests.StripConversions(fallbackOrigin) is IFieldReferenceOperation)
                    && !Literals.ContainsNamedSource(fallbackOrigin, _state.Compilation))
                {
                    if (site.ZeroExempt)
                    {
                        continue;
                    }

                    if (site.ZeroUnproven)
                    {
                        EmitInfo(
                            DiagnosticIds.LiteralBound,
                            site.At,
                            string.Format(CultureInfo.InvariantCulture, "This ?? fallback is {0}; consider whether it is a chosen default or a limit (configuration).", Literals.NounPhrase(fallbackOrigin, site.Text, _store.LiteralFields)));
                        continue;
                    }

                    var phrase = Literals.NounPhrase(fallbackOrigin, site.Text, _store.LiteralFields);
                    Emit(
                        UggDescriptors.LiteralBound,
                        site.At,
                        BoundMessage(site.At, site.How, phrase));
                }
            }

            ReportNarrowings(narrowings);
            ReportParameterDefaults();
            ReportPropertyAndReturnLiterals();
            ReportLiteralWrites();
            ReportDotNetValues();
            DeclaredConstants();
            ReportMissingLimitHalves();
        }

        // A zero handed to a TimeSpan of the analysed code is a chosen time limit only if the value reaches one.
        private void ResolveOwnTimeZeros()
        {
            if (_store.OwnTimeZeros.IsEmpty)
            {
                return;
            }

            var search = new TimeLimitSearch(_state.Compilation, _state.GetSemanticModel);
            foreach (var (target, zero, parameterDefault) in _store.OwnTimeZeros)
            {
                if (!search.Reaches(target))
                {
                    continue;
                }

                if (zero is not null)
                {
                    _store.LiteralBounds.Add(zero);
                }

                if (parameterDefault is not null)
                {
                    _store.ParameterDefaults.Add(parameterDefault);
                }
            }
        }

        private static string DisplayOf(IPropertySymbol property) => property.ToDisplayString();

        // A constant of an enum type names a kind: the order of its numbers is no limit, so comparing values of the enum type with
        // one is no bound. Cast to a number it is a number like any other (the .NET API's own are cleared as named constants).
        private static bool ComparesWithAKind(IOperation? constant)
        {
            if (constant?.Type?.TypeKind != TypeKind.Enum)
            {
                return false;
            }

            var written = constant;
            while (written.Parent is IParenthesizedOperation or IConversionOperation { IsImplicit: true })
            {
                written = written.Parent;
            }

            return written.Parent is IRelationalPatternOperation or IConstantPatternOperation
                or IBinaryOperation
                {
                    OperatorKind: BinaryOperatorKind.Equals or BinaryOperatorKind.NotEquals or BinaryOperatorKind.LessThan
                        or BinaryOperatorKind.LessThanOrEqual or BinaryOperatorKind.GreaterThan or BinaryOperatorKind.GreaterThanOrEqual
                };
        }

        private static string Where(Location location)
        {
            var span = location.GetLineSpan();
            return span.Path + ":" + (span.StartLinePosition.Line + 1).ToString(CultureInfo.InvariantCulture);
        }

        private static (string Path, int Line, int Column) Order(Location location)
        {
            var span = location.GetLineSpan();
            return (span.Path, span.StartLinePosition.Line, span.StartLinePosition.Character);
        }

        private static string SiblingList(IEnumerable<(Location At, string Text)> sites) =>
            string.Join("; ", sites.OrderBy(site => Order(site.At)).Select(site => Where(site.At) + " (" + site.Text + ")"));

        private bool Resolved(ImmutableArray<IFieldSymbol> pending) =>
            pending.All(field => _store.LiteralFields.ContainsKey(field.OriginalDefinition));

        private IPropertySymbol? LimitOf(Provenance value) => LimitOf(_resolver.PropertiesOf(value));

        private IPropertySymbol? LimitOf(ImmutableArray<IPropertySymbol> properties) =>
            properties.Where(property => _limitProperties.Contains(property)).OrderBy(DisplayOf, StringComparer.Ordinal).FirstOrDefault();

        // The guard, when given, is the guard whose own finding this limits error replaces (one cause, one error). It is
        // replaced only while the limits error stands: an override of the limits error leaves the guard's own verdict to the guard.
        private void Emit(DiagnosticDescriptor descriptor, Location location, string message, Location? replaces = null, IOperation? origin = null)
        {
            if (string.Equals(descriptor.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal)
                && Literals.IsUnshownSizeAt(location, _state.Compilation, origin))
            {
                EmitInfo(DiagnosticIds.LiteralBound, location, message, replaces);
                return;
            }

            // A limit that throws, logs or prints when it is reached is no finding, and the guard keeps its own verdict.
            if (_traced.Of(location) == LimitReach.Traced)
            {
                if (string.Equals(descriptor.Id, DiagnosticIds.LiteralBound, StringComparison.Ordinal))
                {
                    _tracedLiteralLocations.Add(location);
                }

                return;
            }

            var key = (location.SourceTree, location.SourceSpan.Start, descriptor.Id);
            if (!_covered.TryGetValue(key, out var covered))
            {
                covered = _state.Sink.Report(Diagnostic.Create(descriptor, location, message), _context.ReportDiagnostic);
                _covered[key] = covered;
            }

            if (!covered && replaces is not null)
            {
                _state.SubsumeGuard(replaces);
            }
        }

        private void EmitInfo(string id, Location location, string message, Location? replaces = null, bool anyPlace = false, bool dotNetValue = false)
        {
            // A limit that throws, logs or prints when it is reached is no finding, and the guard keeps its own verdict.
            if (!dotNetValue && _traced.Of(location, anyPlace) == LimitReach.Traced)
            {
                return;
            }

            var key = (location.SourceTree, location.SourceSpan.Start, id);
            if (!_covered.TryGetValue(key, out var covered))
            {
                var properties = ImmutableDictionary<string, string?>.Empty.Add(DiagnosticProperties.UnprovenMaybe, "true");
                if (dotNetValue)
                {
                    properties = properties.Add(DiagnosticProperties.DotNetValue, "true");
                }

                covered = _state.Sink.Report(
                    Diagnostic.Create(UggDescriptors.For(id, DiagnosticSeverity.Info), location, properties, message),
                    _context.ReportDiagnostic);
                _covered[key] = covered;
            }

            if (!covered && replaces is not null)
            {
                _state.SubsumeGuard(replaces);
            }
        }

        // A configuration type that only a deserializer loads: UGG can't tell settings from a stored record, so what rests on it is an Info.
        private bool IsUnproven(ISymbol member) =>
            ConfigurationTypes.IsUnprovenMember(member, _state.ConfigurationTypes, _state.ProvenConfigurationTypes);

        private static string UnprovenNote(ISymbol member) =>
            string.Format(
                CultureInfo.InvariantCulture,
                "{0} is only loaded by a deserializer, so UGG can't tell whether it is configuration or a stored record; consider marking it with [UnnecessaryGuardGuard.Configuration] if it is configuration.",
                member.ContainingType?.Name);

        // B6: a parameter compared with a literal is a recursion depth when it is passed on as p ± c along a cycle of calls (a method that
        // calls itself, or A calls B and B calls A). The literal then is a bound like any other.
        private void RecursionDepthBounds()
        {
            var next = _store.DepthEdges.ToLookup<DepthEdge, IParameterSymbol, DepthEdge>(edge => edge.From, edge => edge, SymbolEqualityComparer.Default);
            foreach (var site in _store.RecursionBounds.Where(site => ReachesItself(site.Parameter, next)))
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(site.At, site.Text, "recursion depth", site.PendingFields, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: site.Origin));
            }
        }

        // B6 for fields and properties: a member compared with a literal is a depth when a method under recursion (on a call cycle, or
        // reached from one) steps it with ++, --, += c or -= c. Example: Depth++ in a helper of a recursive evaluator, Depth >= MaxDepth.
        private void MemberDepthBounds()
        {
            var changers = _store.MemberChanges.ToLookup<MemberChange, ISymbol, IMethodSymbol>(change => change.Member, change => change.Owner, SymbolEqualityComparer.Default);
            var calls = _store.CallEdges.ToLookup<CallEdge, IMethodSymbol, IMethodSymbol>(edge => edge.From, edge => edge.To, SymbolEqualityComparer.Default);
            var callers = _store.CallEdges.ToLookup<CallEdge, IMethodSymbol, IMethodSymbol>(edge => edge.To, edge => edge.From, SymbolEqualityComparer.Default);
            var underRecursion = new Dictionary<IMethodSymbol, bool>(SymbolEqualityComparer.Default);
            foreach (var site in _store.MemberBounds.Where(site => changers[site.Member].Any(owner => UnderRecursion(owner, calls, callers, underRecursion))))
            {
                _store.LiteralBounds.Add(new LiteralBoundSite(site.At, site.Text, "recursion depth", site.PendingFields, Provenance.Unknown, GuardLocation: null, WrittenProperty: null, Origin: site.Origin));
            }
        }

        private static bool UnderRecursion(IMethodSymbol method, ILookup<IMethodSymbol, IMethodSymbol> calls, ILookup<IMethodSymbol, IMethodSymbol> callers, Dictionary<IMethodSymbol, bool> known)
        {
            if (!known.TryGetValue(method, out var result))
            {
                known[method] = result = Reached(method, callers).Any(candidate => Reached(candidate, calls, includeStart: false).Contains(candidate, SymbolEqualityComparer.Default));
            }

            return result;
        }

        // Every method reachable from the start along the lookup (the start itself only when asked or when it is reached again).
        private static HashSet<IMethodSymbol> Reached(IMethodSymbol start, ILookup<IMethodSymbol, IMethodSymbol> next, bool includeStart = true)
        {
            var seen = new HashSet<IMethodSymbol>(SymbolEqualityComparer.Default);
            var pending = new Stack<IMethodSymbol>(next[start]);
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                foreach (var target in seen.Add(current) ? next[current] : Enumerable.Empty<IMethodSymbol>())
                {
                    pending.Push(target);
                }
            }

            return includeStart ? new HashSet<IMethodSymbol>(seen.Concat(new[] { start }), SymbolEqualityComparer.Default) : seen;
        }

        // True when a chain of calls leads from the parameter back to itself and one of its hops steps the depth (p + c, p - c).
        private static bool ReachesItself(IParameterSymbol start, ILookup<IParameterSymbol, DepthEdge> next)
        {
            var seen = new HashSet<(IParameterSymbol Parameter, bool Stepped)>(new StepComparer());
            var pending = new Stack<(IParameterSymbol Parameter, bool Stepped)>(next[start].Select(edge => (edge.To, edge.Steps)));
            var found = false;
            while (pending.Count > 0)
            {
                var current = pending.Pop();
                found |= current.Stepped && SymbolEqualityComparer.Default.Equals(current.Parameter, start);
                foreach (var edge in seen.Add(current) ? next[current.Parameter] : Enumerable.Empty<DepthEdge>())
                {
                    pending.Push((edge.To, current.Stepped || edge.Steps));
                }
            }

            return found;
        }

        private sealed class StepComparer : IEqualityComparer<(IParameterSymbol Parameter, bool Stepped)>
        {
            public bool Equals((IParameterSymbol Parameter, bool Stepped) x, (IParameterSymbol Parameter, bool Stepped) y) =>
                x.Stepped == y.Stepped && SymbolEqualityComparer.Default.Equals(x.Parameter, y.Parameter);

            public int GetHashCode((IParameterSymbol Parameter, bool Stepped) value) =>
                SymbolEqualityComparer.Default.GetHashCode(value.Parameter) * 2 + (value.Stepped ? 1 : 0);
        }

        // The bounds that are an Info only: a zero compared with a value not proven a quantity or a non-quantity, and a coefficient or offset of a non-literal value.
        private bool ReportInfoOnlyBound(LiteralBoundSite site)
        {
            if (site.IsUnprovenChoice)
            {
                // a zero compared by equality with a value not proven a quantity or a non-quantity.
                EmitInfo(
                    DiagnosticIds.LiteralBound,
                    site.At,
                    string.Equals(site.Position, "?? fallback", StringComparison.Ordinal)
                        ? string.Format(CultureInfo.InvariantCulture, "This ?? fallback is {0}; consider whether it is a chosen default or a limit (configuration).", Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields))
                        : string.Format(CultureInfo.InvariantCulture, "This comparison is with {0}; consider whether it identifies a kind or a state (name it) or is a limit (configuration).", Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields)),
                    anyPlace: true);
                return true;
            }

            if (!string.Equals(site.Position, "clamp", StringComparison.Ordinal) && NamedConstantExpression(site.Origin) is { Count: > 0 } names)
            {
                // a bound written only from constants and .NET values: the composite shape, an Info that names the constants. A constant whose
                // definition is reported as a Warning is reported once, there: a proven finding replaces the unproven one about the same bound.
                var unreported = names.Where(name => !_declaredBound.Contains(name.OriginalDefinition)).ToList();
                if (unreported.Count > 0)
                {
                    EmitInfo(
                        DiagnosticIds.LiteralBound,
                        site.At,
                        string.Format(CultureInfo.InvariantCulture, "This {0} bound combines the constants {1}; consider writing it from its source, configuration, or an override.", site.Position, string.Join(" and ", unreported.Select(name => name.Name))));
                }

                return true;
            }

            if (!string.Equals(site.Position, "clamp", StringComparison.Ordinal) && !Literals.IsParameterlessGetValueOrDefault(site.Origin) && CoefficientOtherOperand(site.Origin) is { } other)
            {
                // a literal together with a non-literal term in a bound: it has twins that are limits and twins that are not.
                var combined = string.Format(CultureInfo.InvariantCulture, "This bound combines {0} with {1}; consider writing it from its source, configuration, or an override.", Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields), other.Syntax);
                // The same constant reported as a Warning at its definition is reported once, there.
                if (IsReportedAtDeclaration(site.Origin))
                {
                    return true;
                }

                if (IsFixedAtCompileTime(other))
                {
                    // The other term is itself a constant, so the bound is a fixed number written in two parts; it may be a limit or a derived value: an Info.
                    EmitInfo(DiagnosticIds.LiteralBound, site.At, combined);
                }
                else
                {
                    // The other term varies at run time (a parameter, a local, a member): the literal is a coefficient or offset of a computed bound, a limit written inline.
                    Emit(UggDescriptors.LiteralBound, site.At, combined);
                }

                return true;
            }

            return false;
        }

        // True when the operand is a compile-time constant or reads a static readonly field (its value is fixed before the program runs).
        private static bool IsFixedAtCompileTime(IOperation operand) =>
            operand.ConstantValue.HasValue
            || ValidityTests.StripConversions(operand) is IFieldReferenceOperation { Field: { IsStatic: true, IsReadOnly: true } };

        // The other operand when the literal is a direct operand of +, -, * or / (n / 2, n - 1, 2 * WordBits, long.MaxValue / 1024).
        private static IOperation? CoefficientOtherOperand(IOperation? origin)
        {
            if (origin is null)
            {
                return null;
            }

            var operand = origin;
            var parent = origin.Parent;
            while (parent is IParenthesizedOperation or IConversionOperation)
            {
                operand = parent;
                parent = parent.Parent;
            }

            return parent is IBinaryOperation { OperatorKind: BinaryOperatorKind.Add or BinaryOperatorKind.Subtract or BinaryOperatorKind.Multiply or BinaryOperatorKind.Divide } binary
                ? (ReferenceEquals(binary.LeftOperand, operand) ? binary.RightOperand : binary.LeftOperand)
                : null;
        }

        // The constants declared in this compilation of a bound that is an expression of only constants and .NET values, or null.
        private List<IFieldSymbol>? NamedConstantExpression(IOperation? origin)
        {
            var fields = new List<IFieldSymbol>();
            return origin is not null && ValidityTests.StripConversions(origin) is IBinaryOperation && CollectNamedLeaves(origin, fields)
                ? fields.Where(field => !field.DeclarationsIn(_state.Compilation).IsEmpty).ToList()
                : null;
        }

        private static bool CollectNamedLeaves(IOperation operation, List<IFieldSymbol> fields)
        {
            switch (ValidityTests.StripConversions(operation))
            {
                case IParenthesizedOperation parenthesized:
                    return CollectNamedLeaves(parenthesized.Operand, fields);
                case IBinaryOperation binary:
                    return CollectNamedLeaves(binary.LeftOperand, fields) && CollectNamedLeaves(binary.RightOperand, fields);
                case IFieldReferenceOperation { Field: var field } when field.IsConst || (field.IsStatic && field.IsReadOnly):
                    if (field.IsConst)
                    {
                        fields.Add(field.OriginalDefinition);
                    }

                    return true;
                default:
                    return false;
            }
        }

        // A static table of numeric literals, and a literal const some use of which bounds or decides something, are reported once, at the declaration.
        private void DeclaredConstants()
        {
            foreach (var site in _store.DeclaredConstants.OrderBy(site => Order(site.At)))
            {
                var isConstant = site.Symbol is IFieldSymbol { IsConst: true } or ILocalSymbol { IsConst: true };
                if (!isConstant || _boundUse.Of(site.Symbol) != BoundKind.None)
                {
                    var position = isConstant ? _boundUse.PositionOf(site.Symbol) : "table";
                    var phrase = isConstant ? "the constant " + site.Symbol.Name + " (" + site.Text + ")" : "the literal " + site.Text;
                    Emit(
                        UggDescriptors.LiteralBound,
                        site.At,
                        string.Equals(position, "loop step", StringComparison.Ordinal)
                            ? string.Format(CultureInfo.InvariantCulture, "This {0} is {1}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", position, phrase)
                            : BoundMessage(site.At, position, phrase));
                }
            }
        }

        private void LiteralBounds(List<(IPropertySymbol Property, Location At, string Text, string How, Location? Guard, IOperation? Origin)> narrowings)
        {
            ResolveOwnTimeZeros();
            var laterWrites = _store.LaterWrites.ToLookup(write => write.Member, write => write.Value, SymbolEqualityComparer.Default);
            foreach (var site in _store.LiteralBounds
                .Where(site => Resolved(site.PendingFields))
                .OrderBy(site => Order(site.At))
                .ThenBy(site => string.Equals(site.Position, "recursion depth", StringComparison.Ordinal) ? 0 : 1))
            {
                if (ShouldSkipLiteralBound(site, laterWrites))
                {
                    continue;
                }

                if (site.ComparedParameter is { } comparedParam && site.LiteralValue is { } literalVal && _dotNetParameters.Contains((comparedParam, literalVal)))
                {
                    NoteDotNetValue(site.Origin);
                    continue;
                }

                if (ReportInfoOnlyBound(site))
                {
                    continue;
                }

                EmitLiteralBound(site, narrowings);
            }
        }

        private bool ShouldSkipLiteralBound(LiteralBoundSite site, ILookup<ISymbol, bool?> laterWrites) =>
            (site.GuardLocation is { } clamp && _state.IsClassOneGuard(clamp))
            || _state.IsInsideClassOnePart(site.At)
            || _identityUse.IsIdentityOnlyConstant(site.Origin)
            || ComparesWithAKind(site.Origin)
            || (string.Equals(site.Position, "choice", StringComparison.Ordinal) && site.ContainingType is { } choiceOwner && _resolver.IsConfigurationType(choiceOwner))
            || (site is { InitializedMember: { } member, Origin: { } first } && (ConstantReads.IsTrue(first) || ConstantReads.IsFalse(first)) && laterWrites[member].Any(written => written != ConstantReads.IsTrue(first)));

        private void EmitLiteralBound(LiteralBoundSite site, List<(IPropertySymbol Property, Location At, string Text, string How, Location? Guard, IOperation? Origin)> narrowings)
        {
            if (site.IsRefusal)
            {
                ReportRefusalLiteralBound(site);
            }
            else if (site.WrittenProperty is { } written && _limitProperties.Contains(written))
            {
                ReportWrittenIntoLimit(site.At, site.Origin, site.Text, written);
            }
            else if (LimitOf(site.NarrowedFrom) is { } property)
            {
                if (!string.Equals(site.Position, "replace", StringComparison.Ordinal))
                {
                    var subsumedGuard = string.Equals(site.Position, "clamp", StringComparison.Ordinal) ? site.GuardLocation : null;
                    narrowings.Add((property, site.At, site.Text, site.Position, subsumedGuard, site.Origin));
                }
            }
            else if (site.Origin is { } passed && DocumentedBuffering.IsNoBuffer(passed))
            {
                // A value .NET defines: an Information (owner, 18 Dec).
                EmitInfo(
                    DiagnosticIds.LiteralBound,
                    site.At,
                    string.Format(CultureInfo.InvariantCulture, "This {0} bound is {1}; consider writing it from its source, configuration, or an override.", site.Position, Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields)));
            }
            else if (!IsReportedAtDeclaration(site.Origin))
            {
                var phrase = Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields);
                Emit(
                    UggDescriptors.LiteralBound,
                    site.At,
                    LiteralBoundMessage(site, phrase) + ZeroFormOf(site.Origin),
                    origin: site.Origin);
            }
        }

        // Overwatch Ruling A (21 Dec, e83504740): a bounding constant declared in the analysed source is reported once at its declaration,
        // and nothing more at a use line whose only bounding term is that constant (or a literal-free const alias of one).
        private bool IsReportedAtDeclaration(IOperation? origin) =>
            IsReportedAtDeclaration(origin, visited: null);

        private bool IsReportedAtDeclaration(IOperation? origin, HashSet<ISymbol>? visited)
        {
            var current = ValidityTests.StripConversions(origin);
            while (current is IParenthesizedOperation parenthesized)
            {
                current = ValidityTests.StripConversions(parenthesized.Operand);
            }

            switch (current)
            {
                case null:
                    return false;
                case IUnaryOperation { OperatorKind: UnaryOperatorKind.Plus or UnaryOperatorKind.Minus } unary:
                    return IsReportedAtDeclaration(unary.Operand, visited);
                case ILocalReferenceOperation { Local: { IsConst: true } local }:
                    return _declaredBound.Contains(local.OriginalDefinition);
                case IFieldReferenceOperation { Field: var field } when field.IsConst || (field.IsStatic && field.IsReadOnly):
                    var def = field.OriginalDefinition;
                    if (_declaredBound.Contains(def))
                    {
                        return true;
                    }

                    if (!def.DeclarationsIn(_state.Compilation).IsEmpty
                        && def.DeclarationsIn(_state.Compilation)[0].GetSyntax() is VariableDeclaratorSyntax { Initializer.Value: { } initValue }
                        && _state.IsAnalyzed(initValue.SyntaxTree))
                    {
                        visited ??= new HashSet<ISymbol>(SymbolEqualityComparer.Default);
                        if (!visited.Add(def))
                        {
                            return false;
                        }

                        var initOp = _state.GetSemanticModel(initValue.SyntaxTree).GetOperation(initValue);
                        if (initOp is not null && !initOp.DescendantsAndSelf().Any(node => node is ILiteralOperation))
                        {
                            var refs = initOp.DescendantsAndSelf().OfType<IFieldReferenceOperation>().ToList();
                            return refs.Count > 0 && refs.All(r => IsReportedAtDeclaration(r, visited));
                        }
                    }

                    return false;
                default:
                    return false;
            }
        }

        // The owner's sentence for a bound that has a moment at which it is reached; a bound with none keeps the other one.
        private string BoundMessage(Location at, string position, string phrase) => BoundMessage(_traced.Of(at), position, phrase);

        private static string BoundMessage(LimitReach reach, string position, string phrase) =>
            reach == LimitReach.Silent
                ? string.Format(CultureInfo.InvariantCulture, "This {0} bound is {1}, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.", position, phrase)
                : string.Format(CultureInfo.InvariantCulture, "This {0} bound is {1}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", position, phrase);

        // The same for a literal that a caller passes to a parameter that holds the bound.
        private string PassedMessage(Location at, string position, string phrase) =>
            _traced.Of(at) == LimitReach.Silent
                ? string.Format(CultureInfo.InvariantCulture, "{0} is passed to a parameter that is a {1} bound, and nothing records when it's reached. Take it from configuration, write it as its source, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.", phrase, position)
                : string.Format(CultureInfo.InvariantCulture, "{0} is passed to a parameter that is a {1} bound. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", phrase, position);

        // A parameter's default: the value itself is never reached at any moment.
        private static string DefaultMessage(string parameter, string position) =>
            string.Format(CultureInfo.InvariantCulture, "The default value of '{0}' is used as a {1} bound. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7002' and Why:.", parameter, position);

        private string LiteralBoundMessage(LiteralBoundSite site, string phrase)
        {
            const string Naming = " Name it (a const or an enum member) if it identifies a kind or a state; if it is a limit, take it from configuration, or throw or log when it's reached. Only if it really can't be any of these, explain it with '// UGG override: UGG7001' and Why:.";
            if (site.IsEquality && string.Equals(site.Position, "switch", StringComparison.Ordinal))
            {
                return string.Format(CultureInfo.InvariantCulture, "This switch label is {0}.{1}", phrase, Naming);
            }

            if (site.IsEquality && string.Equals(site.Position, "comparison", StringComparison.Ordinal))
            {
                return string.Format(CultureInfo.InvariantCulture, "This comparison is with {0}.{1}", phrase, Naming);
            }

            if (string.Equals(site.Position, "loop step", StringComparison.Ordinal))
            {
                return string.Format(CultureInfo.InvariantCulture, "This loop step is {0}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", phrase);
            }

            return BoundMessage(site.At, site.Position, phrase);
        }

        private void ReportRefusalLiteralBound(LiteralBoundSite site)
        {
            var phrase = Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields);
            if (IsReportedAtDeclaration(site.Origin))
            {
                return;
            }

            Emit(
                UggDescriptors.LiteralBound,
                site.At,
                BoundMessage(site.At, site.Position, phrase) + ZeroFormOf(site.Origin),
                origin: site.Origin);
        }

        // "count < 1" and "count >= 1" test a count against zero: the message names that form. Empty for every other literal.
        private string ZeroFormOf(IOperation? origin) =>
            CountAgainstOne.Of(origin, _state.Facts) is { } found
                ? string.Format(CultureInfo.InvariantCulture, " {0} is never negative, so this test can also be written `{0} {1}`.", found.Count, found.ZeroForm)
                : string.Empty;

        // A literal an analyzed caller passes to a parameter that holds a bound is reported at the caller (spec 20.4).
        private void LiteralsPassedThroughParameters()
        {
            foreach (var site in _store.ParameterBounds.OrderBy(site => site.Position, StringComparer.Ordinal))
            {
                var (found, cut) = _resolver.LiteralsPassedTo(site.Value);
                if (cut && !site.Value.Parameters.Any(_boundUse.IsBoundSymbol))
                {
                    EmitInfo(
                        DiagnosticIds.LiteralBound,
                        site.At,
                        string.Format(CultureInfo.InvariantCulture, "The source of this {0} bound passes through more than {1} callers and could not be resolved; consider verifying that the limit comes from configuration.", site.Position, _state.Facts.MaxDepth));
                }

                foreach (var literal in found.OrderBy(literal => Order(literal.Origin.Syntax.GetLocation())))
                {
                    if (!Resolved(literal.PendingFields)
                        || Literals.IsZero(literal.Origin)
                        || Literals.ContainsNamedSource(literal.Origin, _state.Compilation, _state.GetSemanticModel))
                    {
                        continue;
                    }

                    if (Literals.IntegerValue(literal.Origin) is { } size && IsDotNetDefinedForParameters(site.Value.Parameters, size))
                    {
                        NoteDotNetValue(literal.Origin);
                        continue;
                    }

                    if (IsReportedAtDeclaration(literal.Origin))
                    {
                        // The constant's definition is the finding, at every chain length: one constant, one finding.
                        continue;
                    }

                    var phrase = Literals.DemonstrativeNounPhrase(literal.Origin, Literals.TextOf(literal.Origin), _store.LiteralFields);

                    Emit(
                        UggDescriptors.LiteralBound,
                        literal.Origin.Syntax.GetLocation(),
                        PassedMessage(literal.Origin.Syntax.GetLocation(), site.Position, phrase));
                }
            }

            ReportConstructorThresholdLiterals();
        }

        private void ReportConstructorThresholdLiterals()
        {
            var orderingMembers = new HashSet<ISymbol>(_store.OrderingComparedMembers, SymbolEqualityComparer.Default);
            foreach (var (_, ctorParam) in _store.CtorMemberAssignments
                .Where(pair => orderingMembers.Contains(pair.Member) && !_resolver.IsConfigurationType(pair.Parameter.ContainingType))
                .OrderBy(pair => pair.Parameter.ToDisplayString(), StringComparer.Ordinal))
            {
                var found = _resolver.DirectConstructorLiteralsPassedTo(ctorParam);
                foreach (var literal in found.OrderBy(literal => Order(literal.Origin.Syntax.GetLocation())))
                {
                    if (!Resolved(literal.PendingFields)
                        || (Literals.IsZero(literal.Origin) && LimitsCollector.IsIntegerType(literal.Origin.Type))
                        || Literals.ContainsNamedSource(literal.Origin, _state.Compilation, _state.GetSemanticModel)
                        || IsReportedAtDeclaration(literal.Origin))
                    {
                        continue;
                    }

                    var phrase = Literals.DemonstrativeNounPhrase(literal.Origin, Literals.TextOf(literal.Origin), _store.LiteralFields);
                    Emit(
                        UggDescriptors.LiteralBound,
                        literal.Origin.Syntax.GetLocation(),
                        PassedMessage(literal.Origin.Syntax.GetLocation(), "comparison", phrase));
                }
            }
        }

        private void ReportPropertyAndReturnLiterals()
        {
            ReportPropertyInitializers();
            ReportMethodReturnLiterals();
            ReportKeptNumbers();
        }

        private void ReportPropertyInitializers()
        {
            var usedAsBound = new HashSet<IPropertySymbol>(
                _store.ReachedValues.SelectMany(v => v.Properties)
                    .Concat(_store.Narrowings.SelectMany(n => n.From.Properties))
                    .Concat(_store.LiteralBounds.SelectMany(b => b.NarrowedFrom.Properties)),
                SymbolEqualityComparer.Default);
            var literalStaticProps = new HashSet<IPropertySymbol>(
                _store.PropertyInitializers.Where(p => !p.IsStaticForwarding && p.Property.IsStatic).Select(p => p.Property),
                SymbolEqualityComparer.Default);

            foreach (var site in _store.PropertyInitializers.OrderBy(site => Order(site.At)))
            {
                if (ConfigurationTypes.IsMemberOf(site.Property, _state.ConfigurationTypes))
                {
                    continue;
                }

                if (site.IsStaticForwarding)
                {
                    if (ValidityTests.StripConversions(site.Initializer) is IPropertyReferenceOperation { Property: var target }
                        && literalStaticProps.Contains(target.OriginalDefinition)
                        && (usedAsBound.Contains(site.Property) || _boundUse.Of(site.Property) == BoundKind.Bound))
                    {
                        Emit(
                            UggDescriptors.LiteralBound,
                            site.At,
                            string.Format(CultureInfo.InvariantCulture, "This default bound is {0}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", site.Text));
                    }

                    continue;
                }

                var shouldReport = site.Property.IsStatic
                    ? (usedAsBound.Contains(site.Property) || _boundUse.Of(site.Property) == BoundKind.Bound)
                    : (site.Property.SetMethod is { IsInitOnly: true }
                        && !usedAsBound.Contains(site.Property)
                        && Facts.CrossMethod.Contract.Of(site.Property)?.HasClaim != true);
                if (!shouldReport || IsReportedAtDeclaration(site.Initializer))
                {
                    continue;
                }

                var phrase = Literals.NounPhrase(site.Initializer, site.Text, _store.LiteralFields);
                Emit(
                    UggDescriptors.LiteralBound,
                    site.At,
                    string.Format(CultureInfo.InvariantCulture, "This default bound is {0}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", phrase));
            }
        }

        private void ReportMethodReturnLiterals()
        {
            foreach (var (method, at, text, origin) in _store.MethodReturnLiterals.OrderBy(entry => Order(entry.At)))
            {
                if (_boundUse.Of(method) != BoundKind.Bound || IsReportedAtDeclaration(origin))
                {
                    continue;
                }

                var phrase = Literals.NounPhrase(origin, text, _store.LiteralFields);
                Emit(
                    UggDescriptors.LiteralBound,
                    at,
                    string.Format(CultureInfo.InvariantCulture, "This switch bound is {0}. Take it from configuration, or write it as its source. Only if it really can't be either, explain it with '// UGG override: UGG7001' and Why:.", phrase));
            }
        }

        private void ReportKeptNumbers()
        {
            // A number handed on to a constructor is kept where that constructor keeps the parameter.
            var keptIn = _store.CtorMemberAssignments.ToLookup<(ISymbol Member, IParameterSymbol Parameter), ISymbol, ISymbol>(
                pair => pair.Parameter, pair => pair.Member, SymbolEqualityComparer.Default);
            var laterWrites = _store.LaterWrites.ToLookup(write => write.Member, write => write.Value, SymbolEqualityComparer.Default);
            foreach (var (kept, at, text, origin) in _store.KeptNumbers.OrderBy(entry => Order(entry.At)))
            {
                var holders = kept is IParameterSymbol ? keptIn[kept] : new[] { kept };
                var holder = holders.OrderBy(member => member.ToDisplayString(), StringComparer.Ordinal).FirstOrDefault(member => IsKeptBound(member, origin, laterWrites));
                if (holder is null || HasOtherLimitFinding(at) || IsReportedAtDeclaration(origin))
                {
                    continue;
                }

                if (kept is IParameterSymbol parameter
                    && Literals.IntegerValue(origin) is { } passed
                    && IsDotNetDefinedForParameters(ImmutableArray.Create(parameter), passed))
                {
                    NoteDotNetValue(origin);
                    continue;
                }

                var reach = _traced.OfHeld(holder);
                if (reach == LimitReach.Traced)
                {
                    _tracedLiteralLocations.Add(at);
                    continue;
                }

                var phrase = Literals.NounPhrase(origin, text, _store.LiteralFields);
                Emit(UggDescriptors.LiteralBound, at, BoundMessage(reach, _boundUse.PositionOf(holder), phrase), origin: origin);
            }
        }

        // Code outside may set a mutable field or a settable property, so a number there is a default, as a settable property's
        // initializer is. A member that is written again after its object was made holds where the code has got to (a count, the last
        // place, a state), and the number is where it starts. A size is one in every place.
        private bool IsKeptBound(ISymbol holder, IOperation origin, ILookup<ISymbol, bool?> laterWrites) =>
            !ConfigurationTypes.IsMemberOf(holder, _state.ConfigurationTypes)
            && !(holder is IPropertySymbol property && _limitProperties.Contains(property))
            && (SizeofBound.FixedSizes(origin).Any() || (!BoundUse.CanOtherCodeSetLater(holder) && !laterWrites.Contains(holder)))
            && _boundUse.Of(holder) == BoundKind.Bound;

        private void NoteDotNetValue(IOperation? origin)
        {
            if (origin is not null)
            {
                _store.DotNetValues.Add(origin);
            }
        }

        // Owner's rule: a value that is no finding because .NET gives it its meaning is an Information that says "consider", not silence.
        // A place that already has a finding keeps that one alone.
        private void ReportDotNetValues()
        {
            foreach (var (value, atIndexStart) in _store.DotNetValues.Select(value => (value, false))
                .Concat(_store.IndexStarts.Select(value => (value, true)))
                .Where(entry => !_state.IsInsideClassOnePart(entry.Item1.Syntax.GetLocation()))
                .OrderBy(entry => Order(entry.Item1.Syntax.GetLocation())))
            {
                var words = IsWrittenNumber(value) ? Literals.NounPhrase(value, Literals.TextOf(value), _store.LiteralFields) : value.Syntax.ToString();
                EmitInfo(
                    DiagnosticIds.LiteralBound,
                    value.Syntax.GetLocation(),
                    string.Format(
                        CultureInfo.InvariantCulture,
                        "This is {0}, a value .NET gives a meaning here; consider whether that meaning is the one you intend.",
                        atIndexStart ? "0, where indexes start" : words),
                    dotNetValue: true);
            }
        }

        private static bool IsWrittenNumber(IOperation origin) =>
            ValidityTests.StripConversions(origin) is ILiteralOperation or IUnaryOperation { Operand: ILiteralOperation };

        private bool IsDotNetDefinedForParameters(ImmutableArray<IParameterSymbol> parameters, long value) =>
            !parameters.IsEmpty && parameters.All(parameter => _dotNetParameters.Contains((parameter.OriginalDefinition, value)));

        private void ReportNarrowings(List<(IPropertySymbol Property, Location At, string Text, string How, Location? Guard, IOperation? Origin)> narrowings)
        {
            // A traced site is no sibling of the others.
            narrowings.RemoveAll(site => _traced.Of(site.At) == LimitReach.Traced);
            foreach (var group in narrowings.GroupBy(site => site.Property, SymbolEqualityComparer.Default))
            {
                var siblings = SiblingList(group.Select(site => (site.At, site.Text)));
                foreach (var site in group.OrderBy(site => Order(site.At)))
                {
                    if (IsUnproven(site.Property))
                    {
                        EmitInfo(
                            DiagnosticIds.ConfiguredValueNarrowed,
                            site.At,
                            string.Format(
                                CultureInfo.InvariantCulture,
                                "A value from {0}, which may be a limit property, is narrowed or replaced by {1} ({2}). Every narrowing of {0}: {3}. {4}",
                                DisplayOf(site.Property),
                                Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields),
                                site.How,
                                siblings,
                                UnprovenNote(site.Property)),
                            site.Guard ?? site.At);
                        continue;
                    }

                    Emit(
                        UggDescriptors.ConfiguredValueNarrowed,
                        site.At,
                        string.Format(
                            CultureInfo.InvariantCulture,
                            "A value from the limit property {0} is narrowed or replaced by {1} ({2}). Every narrowing of {0}: {3}.",
                            DisplayOf(site.Property),
                            Literals.NounPhrase(site.Origin, site.Text, _store.LiteralFields),
                            site.How,
                            siblings),
                        // A replaced value reported at the literal itself is the same cause (one cause, one error).
                        site.Guard ?? site.At);
                }
            }
        }

        private void ReportParameterDefaults()
        {
            foreach (var site in _store.ParameterDefaults
                .OrderBy(site => site.Parameter.ToDisplayString(), StringComparer.Ordinal)
                .ThenBy(site => string.Equals(site.Position, "default", StringComparison.Ordinal) ? 1 : 0))
            {
                var syntax = site.Parameter.DeclarationsIn(_state.Compilation).FirstOrDefault()?.GetSyntax() as ParameterSyntax;
                if (syntax?.Default?.Value is { } value && _state.IsAnalyzed(value.SyntaxTree))
                {
                    var defaultOp = _state.GetSemanticModel(value.SyntaxTree).GetOperation(value);
                    if (defaultOp is null
                        || LimitsCollector.IsDefaultNotZeroNumber(defaultOp)
                        || (Literals.IsZero(defaultOp) && ValidityTests.StripConversions(defaultOp) is IFieldReferenceOperation)
                        || Literals.ContainsNamedSource(defaultOp, _state.Compilation, _state.GetSemanticModel, dotNetNamedClears: !ConfigurationTypes.IsMemberOf(site.Parameter.ContainingSymbol, ConfigurationTypes.Of(_state.Compilation))))
                    {
                        foreach (var named in Literals.DotNetValuesIn(defaultOp))
                        {
                            _store.DotNetValues.Add(named);
                        }

                        continue;
                    }

                    if (Literals.IntegerValue(defaultOp) is { } defVal && _dotNetParameters.Contains((site.Parameter.OriginalDefinition, defVal)))
                    {
                        NoteDotNetValue(defaultOp);
                        continue;
                    }

                    if (IsUnproven(site.Parameter.ContainingSymbol))
                    {
                        if (DeserializerRecordCheck.IsStoredRecord(_state.Compilation, site.Parameter.ContainingSymbol, _state.ConfigurationTypes, _state.ProvenConfigurationTypes))
                        {
                            continue;
                        }

                        EmitInfo(
                            DiagnosticIds.LiteralParameterDefaultBound,
                            value.GetLocation(),
                            string.Format(CultureInfo.InvariantCulture, "The default value of '{0}' may be used as a {1} bound; {2}", site.Parameter.Name, site.Position, UnprovenNote(site.Parameter.ContainingSymbol)));
                    }
                    else if (Literals.IntegerValue(defaultOp) is { } inherited && DotNetMeaning.DefinesParameterLiteral(site.Parameter, inherited, _state.Compilation))
                    {
                        // The default .NET gives the member this one implements or overrides: an Information (owner, 18 Dec).
                        EmitInfo(DiagnosticIds.LiteralParameterDefaultBound, value.GetLocation(), DefaultMessage(site.Parameter.Name, site.Position));
                    }
                    else
                    {
                        Emit(
                            UggDescriptors.LiteralParameterDefaultBound,
                            value.GetLocation(),
                            DefaultMessage(site.Parameter.Name, site.Position));
                    }
                }
            }
        }

        private void ReportWrittenIntoLimit(Location at, IOperation? origin, string text, IPropertySymbol property)
        {
            var capitalPhrase = Literals.NounPhrase(origin, text, _store.LiteralFields, capitalize: true);
            if (IsUnproven(property))
            {
                EmitInfo(
                    DiagnosticIds.LiteralWrittenIntoLimit,
                    at,
                    string.Format(CultureInfo.InvariantCulture, "{0} is written into {1}, which may be a limit property; {2}", capitalPhrase, DisplayOf(property), UnprovenNote(property)));
                return;
            }

            Emit(
                UggDescriptors.LiteralWrittenIntoLimit,
                at,
                string.Format(CultureInfo.InvariantCulture, "{0} is written into the limit property {1}. Set a limit from configuration, or throw or log when it's reached; the property's default initializer is the one place for a default.", capitalPhrase, DisplayOf(property)));
        }

        private void ReportLiteralWrites()
        {
            foreach (var site in _store.LiteralWrites.Where(site => Resolved(site.PendingFields) && _limitProperties.Contains(site.Property)).OrderBy(site => Order(site.At)))
            {
                ReportWrittenIntoLimit(site.At, site.Origin, site.Text, site.Property);
            }

            foreach (var site in _store.LiteralDefaults.Where(site => Resolved(site.PendingFields)).OrderBy(site => Order(site.At)))
            {
                Emit(
                    UggDescriptors.LiteralWrittenIntoLimit,
                    site.At,
                    string.Format(CultureInfo.InvariantCulture, "The literal default {0} passed to a configuration read is a limit written in code. Put the default in the property's initializer.", site.Text));
            }
        }

        private void ReportMissingLimitHalves()
        {
            foreach (var location in _tracedLiteralLocations.OrderBy(Order))
            {
                EmitMissingLimitHalf(location, TracedWithoutConfigurationMessage);
            }

            foreach (var (at, value) in _store.ConfiguredLimitCandidates.OrderBy(site => Order(site.At)))
            {
                if (IsProvenConfiguredLimit(value) && _traced.Of(at) == LimitReach.Silent)
                {
                    EmitMissingLimitHalf(at, ConfiguredWithoutTraceMessage);
                }
            }
        }

        private bool IsProvenConfiguredLimit(Provenance value) =>
            _resolver.PropertiesOf(value).Any(property => ConfigurationTypes.IsPropertyOf(property, _state.ProvenConfigurationTypes));

        private void EmitMissingLimitHalf(Location location, string message)
        {
            if (HasOtherLimitFinding(location))
            {
                return;
            }

            var key = (location.SourceTree, location.SourceSpan.Start, DiagnosticIds.MissingLimitHalf);
            if (!_covered.ContainsKey(key))
            {
                var covered = _state.Sink.Report(Diagnostic.Create(UggDescriptors.MissingLimitHalf, location, message), _context.ReportDiagnostic);
                _covered[key] = covered;
            }
        }

        private bool HasOtherLimitFinding(Location location) =>
            _covered.ContainsKey((location.SourceTree, location.SourceSpan.Start, DiagnosticIds.LiteralBound))
            || _covered.ContainsKey((location.SourceTree, location.SourceSpan.Start, DiagnosticIds.LiteralParameterDefaultBound))
            || _covered.ContainsKey((location.SourceTree, location.SourceSpan.Start, DiagnosticIds.LiteralWrittenIntoLimit))
            || _covered.ContainsKey((location.SourceTree, location.SourceSpan.Start, DiagnosticIds.ConfiguredValueNarrowed));
    }
}
