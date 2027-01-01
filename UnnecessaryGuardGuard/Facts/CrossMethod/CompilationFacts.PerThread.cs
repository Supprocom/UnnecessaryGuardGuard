using System.Collections.Generic;
using Microsoft.CodeAnalysis;

namespace UnnecessaryGuardGuard.Facts.CrossMethod
{
    internal sealed partial class CompilationFacts
    {
        /// <summary>What this class keeps per thread, for work that goes on on another thread while this one waits.</summary>
        internal struct PerThread
        {
            private HashSet<ISymbol>? _collectionAdds;
            private HashSet<ISymbol>? _returns;
            private HashSet<ISymbol>? _fields;
            private HashSet<(ISymbol Parameter, ISymbol Member)>? _memberQueries;
            private int _memberCuts;
            private HashSet<(ISymbol Method, ISymbol Field)>? _receiverFieldQueries;
            private HashSet<IMethodSymbol>? _validatorQueries;
            private HashSet<IMethodSymbol>? _equalLengthQueries;
            private int _helperDepth;
            private int _untrackedTouches;
            private Dictionary<CompilationFacts, Request?>? _requests;
            private PureCallReceipt.Builder? _receipt;
            private int _helperMargin;

            public static PerThread Capture() => new()
            {
                _collectionAdds = _checkingCollectionAdds,
                _returns = _checkingReturns,
                _fields = _checkingFields,
                _memberQueries = _activeMemberQueries,
                _memberCuts = _activeMemberCuts,
                _receiverFieldQueries = _activeReceiverFieldQueries,
                _validatorQueries = _activeValidatorQueries,
                _equalLengthQueries = _activeEqualLengthQueries,
                _helperDepth = _helperEvalDepth,
                _untrackedTouches = _untrackedCompFactsTouches,
                _requests = _threadRequests,
                _receipt = _activeReceipt,
                _helperMargin = _minHelperMargin,
            };

            public readonly void TakeOver()
            {
                _checkingCollectionAdds = _collectionAdds;
                _checkingReturns = _returns;
                _checkingFields = _fields;
                _activeMemberQueries = _memberQueries;
                _activeMemberCuts = _memberCuts;
                _activeReceiverFieldQueries = _receiverFieldQueries;
                _activeValidatorQueries = _validatorQueries;
                _activeEqualLengthQueries = _equalLengthQueries;
                _helperEvalDepth = _helperDepth;
                _untrackedCompFactsTouches = _untrackedTouches;
                _threadRequests = _requests;
                _activeReceipt = _receipt;
                _minHelperMargin = _helperMargin;
            }
        }
    }
}
