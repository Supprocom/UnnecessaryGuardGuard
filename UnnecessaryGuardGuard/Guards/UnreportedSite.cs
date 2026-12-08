using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Guards
{
    /// <summary>The forms of the guards by the principle that 0.1.0 counts but does not report (spec 2.2).</summary>
    internal enum UnreportedForm
    {
        /// <summary><c>x ?? y</c>: a replace.</summary>
        Coalesce,

        /// <summary><c>x ??= y</c>: a replace.</summary>
        CoalesceAssignment,

        /// <summary><c>if (x == null) x = y;</c>, the shape of <c>??=</c>: a replace.</summary>
        LazyInit,

        /// <summary><c>x?.M()</c>: a skip.</summary>
        ConditionalAccess,

        /// <summary><c>Enumerable.Where</c> or <c>Queryable.Where</c>: a skip.</summary>
        Where,
    }

    /// <summary>One guard by the principle that 0.1.0 counts but does not report.</summary>
    /// <param name="Node">The expression or statement.</param>
    /// <param name="Form">Its form.</param>
    /// <param name="Diverting">The part that substitutes (the default, the assigned value) or that is skipped (the access, the predicate).</param>
    internal sealed record UnreportedSite(SyntaxNode Node, UnreportedForm Form, SyntaxNode Diverting)
    {
        /// <summary>The guard kind of the form: replace or skip.</summary>
        public GuardKind Kind => Form is UnreportedForm.ConditionalAccess or UnreportedForm.Where ? GuardKind.Skip : GuardKind.Replace;

        /// <summary>The form as the source writes it.</summary>
        public string FormText => Form switch
        {
            UnreportedForm.Coalesce => "??",
            UnreportedForm.CoalesceAssignment => "??=",
            UnreportedForm.LazyInit => "if (x == null) x = ...",
            UnreportedForm.ConditionalAccess => "?.",
            UnreportedForm.Where => "Where",
            _ => throw new System.Diagnostics.UnreachableException("An UnreportedForm member has no branch here."),
        };
    }
}
