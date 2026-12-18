using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>
    /// Applies the exact move-and-delete fix a Class 2 diagnostic (UGG2001, UGG2002 or UGG2003) names, and builds a probe
    /// copy of the original program that records whether the reported guard failed on a given input.
    /// </summary>
    internal static class ClassTwoFixer
    {
        public static (string FixedSource, string ProbeSource) Apply(ProgramSpec program, Diagnostic report, ProgramSpan batchSpan)
        {
            string singleSource = ProgramRenderer.RenderSingle(program, edit: null);
            SyntaxTree tree = CSharpSyntaxTree.ParseText(singleSource);
            SyntaxNode root = tree.GetRoot();
            SourceText text = tree.GetText();
            int lineDelta = batchSpan.StartLine - ProgramRenderer.SingleProgramStartLine;
            int charDelta = batchSpan.Start - ProgramRenderer.PreludeLength;
            var singleSpan = new TextSpan(report.Location.SourceSpan.Start - charDelta, report.Location.SourceSpan.Length);
            string message = report.GetMessage(CultureInfo.InvariantCulture);

            return report.Id switch
            {
                "UGG2001" => FixLoopInvariant(singleSource, root, text, singleSpan, message, lineDelta),
                "UGG2002" when message.StartsWith("The same test stands at ", StringComparison.Ordinal) =>
                    FixSameGuardInMethod(singleSource, root, text, singleSpan, message, lineDelta),
                "UGG2002" => FixSameGuardAcrossCalls(singleSource, root, text, singleSpan, message, lineDelta),
                "UGG2003" => FixOutsideBoundary(singleSource, root, singleSpan, message),
                _ => throw new InvalidOperationException("Unexpected Class 2 ID: " + report.Id),
            };
        }

        private static (string FixedSource, string ProbeSource) FixLoopInvariant(
            string source,
            SyntaxNode root,
            SourceText text,
            TextSpan singleSpan,
            string message,
            int lineDelta)
        {
            const string Marker = "before the loop at line ";
            int start = message.IndexOf(Marker, StringComparison.Ordinal) + Marker.Length;
            int batchLoopLine = int.Parse(message.AsSpan(start).TrimEnd('.'), CultureInfo.InvariantCulture);
            int loopLine = batchLoopLine - lineDelta;
            StatementSyntax loopStmt = FindLoopAtLine(root, text, loopLine);
            string indent = IndentAt(text, loopStmt.SpanStart);

            if (FindStatementGuard(root, singleSpan) is { } guardStmt)
            {
                string moved = MovedIfOrCallText(guardStmt) + "\n" + indent;
                var fixedEdits = new List<(TextSpan Span, string Replacement)>
                {
                    (new TextSpan(loopStmt.SpanStart, 0), moved),
                    RemovalEditForGuardStatement(guardStmt),
                };
                var probeEdits = new List<(TextSpan Span, string Replacement)>
                {
                    (guardStmt.Span, ProbeStatementText(guardStmt)),
                };
                return (ApplyEdits(source, fixedEdits), ApplyEdits(source, probeEdits));
            }

            ExpressionSyntax clampExpr = FindClampExpression(root, singleSpan);
            var clampFixed = new List<(TextSpan Span, string Replacement)>
            {
                (new TextSpan(loopStmt.SpanStart, 0), "var __hoistedClamp = " + clampExpr + ";\n" + indent),
                (clampExpr.Span, "__hoistedClamp"),
            };
            var clampProbe = new List<(TextSpan Span, string Replacement)>
            {
                (clampExpr.Span, ProbeClampText(clampExpr)),
            };
            return (ApplyEdits(source, clampFixed), ApplyEdits(source, clampProbe));
        }

        private static (string FixedSource, string ProbeSource) FixSameGuardInMethod(
            string source,
            SyntaxNode root,
            SourceText text,
            TextSpan singleSpan,
            string message,
            int lineDelta)
        {
            const string Prefix = "The same test stands at ";
            const string Mid = ", and every path from ";
            const string Tail = " reaches one of them.";
            int midAt = message.IndexOf(Mid, StringComparison.Ordinal);
            int tailAt = message.IndexOf(Tail, midAt, StringComparison.Ordinal);
            string othersPart = message.Substring(Prefix.Length, midAt - Prefix.Length);
            int domLine = ParseFileLine(message.Substring(midAt + Mid.Length, tailAt - (midAt + Mid.Length))) - lineDelta;

            StatementSyntax ownGuard = FindStatementGuard(root, singleSpan)
                ?? throw new InvalidOperationException("No statement guard at UGG2002 span.");
            var allGuards = new List<StatementSyntax> { ownGuard };
            foreach (string item in othersPart.Split(", "))
            {
                int otherLine = ParseFileLine(item) - lineDelta;
                StatementSyntax sibling = FindStatementGuardOnLine(root, text, otherLine);
                if (allGuards.All(existing => existing.Span != sibling.Span))
                {
                    allGuards.Add(sibling);
                }
            }

            int insertAt = FirstNonWhitespaceOnLine(text, domLine);
            string indent = IndentAt(text, insertAt);
            var fixedEdits = new List<(TextSpan Span, string Replacement)>
            {
                (new TextSpan(insertAt, 0), MovedIfOrCallText(ownGuard) + "\n" + indent),
            };
            var probeEdits = new List<(TextSpan Span, string Replacement)>();
            foreach (StatementSyntax guard in allGuards)
            {
                fixedEdits.Add(RemovalEditForGuardStatement(guard));
                probeEdits.Add((guard.Span, ProbeStatementText(guard)));
            }

            return (ApplyEdits(source, fixedEdits), ApplyEdits(source, probeEdits));
        }

        private static (string FixedSource, string ProbeSource) FixSameGuardAcrossCalls(
            string source,
            SyntaxNode root,
            SourceText text,
            TextSpan singleSpan,
            string message,
            int lineDelta)
        {
            const string CallsMarker = "(calls at ";
            int callsStart = message.IndexOf(CallsMarker, StringComparison.Ordinal) + CallsMarker.Length;
            int callsEnd = message.IndexOf(')', callsStart);
            var callLines = message.Substring(callsStart, callsEnd - callsStart)
                .Split(", ")
                .Select(item => ParseFileLine(item) - lineDelta)
                .ToHashSet();

            StatementSyntax ownGuard = FindStatementGuard(root, singleSpan)
                ?? throw new InvalidOperationException("No callee guard at UGG2002 span.");
            MethodDeclarationSyntax ownCallee = ownGuard.Ancestors().OfType<MethodDeclarationSyntax>().First();
            (int paramIndex, string paramName) = FindTestedParameter(ownCallee, ownGuard);

            var generatedMethods = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(m => m.SpanStart >= ProgramRenderer.PreludeLength)
                .ToDictionary(m => m.Identifier.ValueText, StringComparer.Ordinal);
            var matchedCalls = FindCallsOnLines(root, text, callLines, generatedMethods);

            var fixedEdits = new List<(TextSpan Span, string Replacement)>();
            var probeEdits = new List<(TextSpan Span, string Replacement)>();
            foreach (MethodDeclarationSyntax callee in matchedCalls.Select(c => c.Callee).Distinct())
            {
                StatementSyntax leading = callee.Body?.Statements.FirstOrDefault()
                    ?? throw new InvalidOperationException("Callee has no body statement.");
                fixedEdits.Add(RemovalEditForGuardStatement(leading));
                probeEdits.Add((leading.Span, ProbeStatementText(leading)));
            }

            foreach (var callerGroup in matchedCalls.GroupBy(c => c.Caller))
            {
                string argText = callerGroup.First().Call.ArgumentList.Arguments[paramIndex].Expression.ToString();
                string callerGuard = ReplaceIdentifierTokens(MovedIfOrCallText(ownGuard), paramName, argText);
                StatementSyntax anchor = callerGroup.Key.Body!.Statements
                    .First(stmt => callerGroup.Any(c => stmt.Span.Contains(c.Call.Span)));
                string indent = IndentAt(text, anchor.SpanStart);
                fixedEdits.Add((new TextSpan(anchor.SpanStart, 0), callerGuard + "\n" + indent));
            }

            return (ApplyEdits(source, fixedEdits), ApplyEdits(source, probeEdits));
        }

        /// <summary>The type and member of an Error or Warning UGG2003 text ("'T.M' is tested here, but values of T ..."); any other text fails loudly with the whole message.</summary>
        internal static string[] TypeAndMemberOfOutsideBoundary(string message)
        {
            int quoteEnd = message.IndexOf("' is tested here, but values of ", StringComparison.Ordinal);
            if (quoteEnd < 1 || message[0] != '\'')
            {
                throw new InvalidOperationException("The soundness lane does not understand this UGG2003 text: " + message);
            }

            string[] typeAndMember = message.Substring(1, quoteEnd - 1).Split('.');
            return typeAndMember.Length == 2
                ? typeAndMember
                : throw new InvalidOperationException("The soundness lane does not understand this UGG2003 text: " + message);
        }

        private static (string FixedSource, string ProbeSource) FixOutsideBoundary(
            string source,
            SyntaxNode root,
            TextSpan singleSpan,
            string message)
        {
            string[] typeAndMember = TypeAndMemberOfOutsideBoundary(message);
            string typeName = typeAndMember[0];
            string memberName = typeAndMember[1];
            const string InsideMarker = "are only made inside ";
            const string EndMarker = ". The bound belongs there.";
            int insideAt = message.IndexOf(InsideMarker, StringComparison.Ordinal) + InsideMarker.Length;
            int endAt = message.IndexOf(EndMarker, insideAt, StringComparison.Ordinal);
            var boundaryNames = SplitTopLevelCommas(message.Substring(insideAt, endAt - insideAt))
                .Select(ExtractSimpleMethodName)
                .ToHashSet(StringComparer.Ordinal);

            var boundaryMethods = root.DescendantNodes().OfType<MethodDeclarationSyntax>()
                .Where(m => m.SpanStart >= ProgramRenderer.PreludeLength && boundaryNames.Contains(m.Identifier.ValueText))
                .ToList();

            if (FindStatementGuard(root, singleSpan) is IfStatementSyntax ifStmt)
            {
                return MoveRefuseOrReplaceIntoBoundaries(source, ifStmt, memberName, boundaryMethods);
            }

            ExpressionSyntax clampExpr = FindClampExpression(root, singleSpan);
            return MoveClampIntoBoundaries(source, clampExpr, typeName, memberName, boundaryMethods);
        }

        private static (string FixedSource, string ProbeSource) MoveRefuseOrReplaceIntoBoundaries(
            string source,
            IfStatementSyntax ifStmt,
            string memberName,
            IReadOnlyList<MethodDeclarationSyntax> boundaryMethods)
        {
            MemberAccessExpressionSyntax access = ifStmt.DescendantNodes().OfType<MemberAccessExpressionSyntax>()
                .First(m => string.Equals(m.Name.Identifier.ValueText, memberName, StringComparison.Ordinal));
            string receiverText = access.Expression.ToString();
            string boundaryGuard = ReplaceSubExpression(MovedIfOrCallText(ifStmt), receiverText + "." + memberName, "__b." + memberName);

            var fixedEdits = new List<(TextSpan Span, string Replacement)> { RemovalEditForGuardStatement(ifStmt) };
            foreach (MethodDeclarationSyntax method in boundaryMethods)
            {
                if (method.ExpressionBody is { } arrow && method.SemicolonToken != default)
                {
                    var span = TextSpan.FromBounds(arrow.SpanStart, method.SemicolonToken.Span.End);
                    string body = "\n        {\n            var __b = " + arrow.Expression + ";\n            " + boundaryGuard + "\n            return __b;\n        }";
                    fixedEdits.Add((span, body));
                }
                else if (method.Body is { } block)
                {
                    foreach (ReturnStatementSyntax ret in block.DescendantNodes().OfType<ReturnStatementSyntax>().Where(r => r.Expression is not null))
                    {
                        fixedEdits.Add((ret.Span, "{ var __b = " + ret.Expression + "; " + boundaryGuard + " return __b; }"));
                    }
                }
            }

            var probeEdits = new List<(TextSpan Span, string Replacement)> { (ifStmt.Span, ProbeStatementText(ifStmt)) };
            return (ApplyEdits(source, fixedEdits), ApplyEdits(source, probeEdits));
        }

        private static (string FixedSource, string ProbeSource) MoveClampIntoBoundaries(
            string source,
            ExpressionSyntax clampExpr,
            string typeName,
            string memberName,
            IReadOnlyList<MethodDeclarationSyntax> boundaryMethods)
        {
            MemberAccessExpressionSyntax access = clampExpr.DescendantNodes().OfType<MemberAccessExpressionSyntax>()
                .First(m => string.Equals(m.Name.Identifier.ValueText, memberName, StringComparison.Ordinal));
            string clampTemplate = clampExpr.ToString();
            string accessText = access.ToString();

            var fixedEdits = new List<(TextSpan Span, string Replacement)> { (clampExpr.Span, accessText) };
            foreach (MethodDeclarationSyntax method in boundaryMethods)
            {
                foreach (ObjectCreationExpressionSyntax creation in method.DescendantNodes().OfType<ObjectCreationExpressionSyntax>()
                    .Where(c => c.Type.ToString().EndsWith(typeName, StringComparison.Ordinal)))
                {
                    if (creation.ArgumentList is { Arguments.Count: > 0 } args)
                    {
                        ExpressionSyntax arg = args.Arguments[0].Expression;
                        fixedEdits.Add((arg.Span, ReplaceSubExpression(clampTemplate, accessText, "(" + arg + ")")));
                    }
                    else if (creation.Initializer is { } init)
                    {
                        AssignmentExpressionSyntax assign = init.Expressions.OfType<AssignmentExpressionSyntax>()
                            .First(a => string.Equals(a.Left.ToString(), memberName, StringComparison.Ordinal));
                        fixedEdits.Add((assign.Right.Span, ReplaceSubExpression(clampTemplate, accessText, "(" + assign.Right + ")")));
                    }
                }
            }

            var probeEdits = new List<(TextSpan Span, string Replacement)> { (clampExpr.Span, ProbeClampText(clampExpr)) };
            return (ApplyEdits(source, fixedEdits), ApplyEdits(source, probeEdits));
        }

        private static List<(MethodDeclarationSyntax Caller, MethodDeclarationSyntax Callee, InvocationExpressionSyntax Call)> FindCallsOnLines(
            SyntaxNode root,
            SourceText text,
            HashSet<int> callLines,
            Dictionary<string, MethodDeclarationSyntax> generatedMethods)
        {
            var result = new List<(MethodDeclarationSyntax, MethodDeclarationSyntax, InvocationExpressionSyntax)>();
            foreach (InvocationExpressionSyntax call in root.DescendantNodes().OfType<InvocationExpressionSyntax>())
            {
                int line = text.Lines.GetLineFromPosition(call.SpanStart).LineNumber + 1;
                string calleeName = call.Expression is IdentifierNameSyntax id ? id.Identifier.ValueText : string.Empty;
                if (callLines.Contains(line)
                    && generatedMethods.TryGetValue(calleeName, out MethodDeclarationSyntax? callee)
                    && call.Ancestors().OfType<MethodDeclarationSyntax>().FirstOrDefault() is { } caller)
                {
                    result.Add((caller, callee, call));
                }
            }

            return result;
        }

        private static (int Index, string Name) FindTestedParameter(MethodDeclarationSyntax callee, StatementSyntax guard)
        {
            var usedNames = guard.DescendantTokens()
                .Where(t => t.IsKind(SyntaxKind.IdentifierToken))
                .Select(t => t.ValueText)
                .ToHashSet(StringComparer.Ordinal);
            for (int index = 0; index < callee.ParameterList.Parameters.Count; index++)
            {
                string name = callee.ParameterList.Parameters[index].Identifier.ValueText;
                if (usedNames.Contains(name))
                {
                    return (index, name);
                }
            }

            throw new InvalidOperationException("No callee parameter found in guard.");
        }

        private static StatementSyntax FindLoopAtLine(SyntaxNode root, SourceText text, int line)
        {
            TextLine textLine = text.Lines[line - 1];
            return root.DescendantNodes().OfType<StatementSyntax>()
                .First(s => s is ForStatementSyntax or WhileStatementSyntax or DoStatementSyntax or CommonForEachStatementSyntax
                    && s.SpanStart >= textLine.Start && s.SpanStart <= textLine.End);
        }

        private static StatementSyntax? FindStatementGuard(SyntaxNode root, TextSpan span)
        {
            SyntaxNode node = root.FindNode(span, getInnermostNodeForTie: true);
            if (node is IfStatementSyntax directIf && directIf.IfKeyword.SpanStart == span.Start)
            {
                return directIf;
            }

            if (node.FirstAncestorOrSelf<IfStatementSyntax>() is { } enclosingIf
                && enclosingIf.IfKeyword.SpanStart == span.Start
                && enclosingIf.CloseParenToken.Span.End == span.End)
            {
                return enclosingIf;
            }

            if (node.FirstAncestorOrSelf<InvocationExpressionSyntax>() is { Span: var invSpan, Parent: ExpressionStatementSyntax exprStmt }
                && invSpan == span)
            {
                return exprStmt;
            }

            return null;
        }

        private static StatementSyntax FindStatementGuardOnLine(SyntaxNode root, SourceText text, int line)
        {
            TextLine textLine = text.Lines[line - 1];
            return root.DescendantNodes().OfType<StatementSyntax>()
                .First(s => (s is IfStatementSyntax or ExpressionStatementSyntax)
                    && s.SpanStart >= textLine.Start && s.SpanStart <= textLine.End);
        }

        private static ExpressionSyntax FindClampExpression(SyntaxNode root, TextSpan span) =>
            root.DescendantNodes().OfType<ExpressionSyntax>().First(e => e.Span == span);

        private static (TextSpan Span, string Replacement) RemovalEditForGuardStatement(StatementSyntax guard)
        {
            if (guard is IfStatementSyntax { Else: { } elseClause } ifStmt)
            {
                bool thenDiverts = Diverts(ifStmt.Statement);
                return (ifStmt.Span, thenDiverts ? elseClause.Statement.ToString() : ifStmt.Statement.ToString());
            }

            return (guard.Span, string.Empty);
        }

        private static string MovedIfOrCallText(StatementSyntax guard)
        {
            if (guard is IfStatementSyntax { Else: { } elseClause } ifStmt)
            {
                return Diverts(ifStmt.Statement)
                    ? "if (" + ifStmt.Condition + ") " + ifStmt.Statement
                    : "if (!(" + ifStmt.Condition + ")) " + elseClause.Statement;
            }

            return guard.ToString();
        }

        private static string ProbeStatementText(StatementSyntax guard)
        {
            if (guard is IfStatementSyntax ifStmt)
            {
                if (ifStmt.Else is { } elseClause && !Diverts(ifStmt.Statement) && Diverts(elseClause.Statement))
                {
                    return "if (" + ifStmt.Condition + ") " + ifStmt.Statement + " else { GuardFired = true; " + elseClause.Statement + " }";
                }

                string elseSuffix = ifStmt.Else is null ? string.Empty : " " + ifStmt.Else;
                return "if (" + ifStmt.Condition + ") { GuardFired = true; " + ifStmt.Statement + " }" + elseSuffix;
            }

            return "try { " + guard + " } catch { GuardFired = true; throw; }";
        }

        private static string ProbeClampText(ExpressionSyntax clampExpr)
        {
            string raw = clampExpr switch
            {
                InvocationExpressionSyntax inv when inv.ArgumentList.Arguments.Count > 0 => inv.ArgumentList.Arguments[0].Expression.ToString(),
                ConditionalExpressionSyntax cond => cond.WhenTrue is LiteralExpressionSyntax ? cond.WhenFalse.ToString() : cond.WhenTrue.ToString(),
                _ => throw new InvalidOperationException("Unsupported clamp expression: " + clampExpr),
            };
            return "ClampProbe((" + raw + "), () => (" + clampExpr + "))";
        }

        private static bool Diverts(StatementSyntax branch) =>
            branch.DescendantNodesAndSelf().Any(n => n is ThrowStatementSyntax or ReturnStatementSyntax or BreakStatementSyntax or ContinueStatementSyntax);

        private static int ParseFileLine(string location) =>
            int.Parse(location.AsSpan(location.LastIndexOf(':') + 1), CultureInfo.InvariantCulture);

        private static int FirstNonWhitespaceOnLine(SourceText text, int line)
        {
            TextLine textLine = text.Lines[line - 1];
            int pos = textLine.Start;
            while (pos < textLine.End && char.IsWhiteSpace(text[pos]))
            {
                pos++;
            }

            return pos;
        }

        private static string IndentAt(SourceText text, int position)
        {
            TextLine line = text.Lines.GetLineFromPosition(position);
            int length = 0;
            while (line.Start + length < position && char.IsWhiteSpace(text[line.Start + length]))
            {
                length++;
            }

            return text.ToString(new TextSpan(line.Start, length));
        }

        private static List<string> SplitTopLevelCommas(string list)
        {
            var items = new List<string>();
            int depth = 0;
            int start = 0;
            for (int index = 0; index < list.Length; index++)
            {
                if (list[index] == '(' || list[index] == '<')
                {
                    depth++;
                }
                else if (list[index] == ')' || list[index] == '>')
                {
                    depth--;
                }
                else if (depth == 0 && index + 1 < list.Length && list[index] == ',' && list[index + 1] == ' ')
                {
                    items.Add(list.Substring(start, index - start));
                    start = index + 2;
                    index++;
                }
            }

            items.Add(list.Substring(start));
            return items;
        }

        private static string ExtractSimpleMethodName(string displayName)
        {
            int paren = displayName.IndexOf('(', StringComparison.Ordinal);
            string head = paren < 0 ? displayName : displayName.Substring(0, paren);
            int dot = head.LastIndexOf('.');
            return dot < 0 ? head : head.Substring(dot + 1);
        }

        private static string ReplaceIdentifierTokens(string code, string oldIdentifier, string newExpression)
        {
            IEnumerable<SyntaxToken> tokens = SyntaxFactory.ParseTokens(code);
            var builder = new StringBuilder();
            foreach (SyntaxToken token in tokens)
            {
                builder.Append(token.LeadingTrivia.ToFullString());
                builder.Append(token.IsKind(SyntaxKind.IdentifierToken) && string.Equals(token.ValueText, oldIdentifier, StringComparison.Ordinal)
                    ? newExpression
                    : token.Text);
                builder.Append(token.TrailingTrivia.ToFullString());
            }

            return builder.ToString();
        }

        private static string ReplaceSubExpression(string text, string target, string replacement) =>
            text.Replace(target, replacement, StringComparison.Ordinal);

        private static string ApplyEdits(string source, IReadOnlyList<(TextSpan Span, string Replacement)> edits)
        {
            var ordered = edits
                .OrderByDescending(e => e.Span.Start)
                .ThenByDescending(e => e.Span.Length)
                .ToList();
            var builder = new StringBuilder(source);
            foreach (var (span, replacement) in ordered)
            {
                builder.Remove(span.Start, span.Length);
                builder.Insert(span.Start, replacement);
            }

            return builder.ToString();
        }
    }
}
