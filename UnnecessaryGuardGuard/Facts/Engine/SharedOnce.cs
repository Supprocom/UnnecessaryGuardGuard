using System;
using System.Runtime.ExceptionServices;

namespace UnnecessaryGuardGuard.Facts.Engine
{
    /// <summary>
    /// As <see cref="Lazy{T}"/> with execution and publication, for values whose computation solves bodies: its waits are seen by
    /// <see cref="Turns"/>, so a thread waiting for a solve can be told that the solving thread waits for it here.
    /// </summary>
    internal sealed class SharedOnce<T> : Turn
    {
        private Func<T>? _factory;
        private T _value = default!;
        private ExceptionDispatchInfo? _failure;
        private volatile bool _published;

        public SharedOnce(Func<T> factory) => _factory = factory;

        /// <summary>True once the value is there.</summary>
        public bool IsValueCreated => _published && _failure is null;

        /// <summary>The value, computed by the first thread that asks; an exception of that computation is thrown to everyone who asks.</summary>
        public T Value
        {
            get
            {
                if (!_published)
                {
                    Produce();
                }

                _failure?.Throw();
                return _value;
            }
        }

        private void Produce()
        {
            if (!Turns.TakeOrWait(this))
            {
                return;
            }

            try
            {
                _value = _factory!();
            }
            catch (Exception exception) when (Remember(exception))
            {
                throw;
            }
            finally
            {
                _factory = null;
                _published = true;
                Turns.Finish(this);
            }
        }

        private bool Remember(Exception exception)
        {
            _failure = ExceptionDispatchInfo.Capture(exception);
            return false;
        }
    }
}
