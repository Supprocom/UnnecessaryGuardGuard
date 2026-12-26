using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Operations;

namespace UnnecessaryGuardGuard.Tests.Soundness
{
    /// <summary>What one generated program uses: the operation tree of its code and its text, as the tally reads them.</summary>
    internal sealed partial class FactSourceProbe
    {
        private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(30);

        private readonly HashSet<string> _ops = new(StringComparer.Ordinal);
        private readonly string _text;

        private FactSourceProbe(ProgramSpec program, string text)
        {
            Program = program;
            _text = text;
        }

        public ProgramSpec Program { get; }

        public bool Packable => Program.Packable;

        /// <summary>True when the program does any of the named operations.</summary>
        public bool Op(params string[] ids) => ids.Any(_ops.Contains);

        /// <summary>True when the program does an operation whose name starts with the prefix.</summary>
        public bool OpPrefix(string prefix) => _ops.Any(id => id.StartsWith(prefix, StringComparison.Ordinal));

        /// <summary>True when the program's text matches the pattern.</summary>
        public bool Text(string pattern) => Regex.IsMatch(_text, pattern, RegexOptions.CultureInvariant, Timeout);

        /// <summary>True when the program's shape name starts with the prefix.</summary>
        public bool Shape(string prefix) => Program.Shape.StartsWith(prefix, StringComparison.Ordinal);

        /// <summary>True when the program puts the contract attribute on a member of the given kind.</summary>
        public bool Contract(string attribute, string target)
        {
            string attributeText = @"\[UnnecessaryGuardGuard\." + attribute + @"(\([^)]*\))?\]";
            string pattern = target switch
            {
                "parameter" => @"[(,]\s*" + attributeText + @"\s*[\w\[\]<>?]+\s+\w+\s*[,)=]",
                "return" => @"\[return: UnnecessaryGuardGuard\." + attribute + @"(\([^)]*\))?\]",
                "field" => attributeText + @"\s*(public|private|internal)\s+(static\s+)?(readonly\s+)?[\w\[\]<>?]+\s+\w+\s*[;=]",
                _ => attributeText + @"\s*(public|private|internal)\s+(static\s+)?[\w\[\]<>?]+\s+\w+\s*\{",
            };
            return Text(pattern);
        }

        /// <summary>The programs of a rendered batch, with what each of them uses.</summary>
        public static IReadOnlyList<FactSourceProbe> Read(string source, IReadOnlyList<ProgramSpan> programSpans, CSharpCompilation compilation)
        {
            var probes = programSpans.Select(span => new FactSourceProbe(span.Program, source.Substring(span.Start, span.Length))).ToList();
            SyntaxTree tree = compilation.SyntaxTrees[0];
            SemanticModel model = compilation.GetSemanticModel(tree);
            foreach (SyntaxNode node in tree.GetRoot().DescendantNodes())
            {
                int index = IndexOf(programSpans, node.SpanStart);
                IOperation? root = index < 0 ? null : RootOperation(model, node);
                if (root is not null)
                {
                    ISymbol? method = node is BaseMethodDeclarationSyntax or AccessorDeclarationSyntax ? model.GetDeclaredSymbol(node) : null;
                    probes[index].Visit(root, method);
                }
            }

            foreach (FactSourceProbe probe in probes)
            {
                probe.Finish();
            }

            return probes;
        }

        private static int IndexOf(IReadOnlyList<ProgramSpan> programSpans, int position)
        {
            for (int index = 0; index < programSpans.Count; index++)
            {
                if (programSpans[index].Contains(position))
                {
                    return index;
                }
            }

            return -1;
        }

        private static IOperation? RootOperation(SemanticModel model, SyntaxNode node) =>
            node switch
            {
                MethodDeclarationSyntax or ConstructorDeclarationSyntax => model.GetOperation(node),
                AccessorDeclarationSyntax { Body: not null } or AccessorDeclarationSyntax { ExpressionBody: not null } => model.GetOperation(node),
                EqualsValueClauseSyntax { Parent: VariableDeclaratorSyntax { Parent: VariableDeclarationSyntax { Parent: FieldDeclarationSyntax } } or PropertyDeclarationSyntax } initializer => model.GetOperation(initializer.Value),
                ArrowExpressionClauseSyntax { Parent: PropertyDeclarationSyntax } arrow => model.GetOperation(arrow.Expression),
                _ => null,
            };

        private void Visit(IOperation root, ISymbol? method)
        {
            foreach (IOperation op in root.DescendantsAndSelf())
            {
                Classify(op, method);
            }
        }

        private void Add(string id) => _ops.Add(id);
    }
}
