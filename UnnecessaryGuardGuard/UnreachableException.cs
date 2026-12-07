namespace System.Diagnostics
{
    /// <summary>The exception that netstandard2.0 lacks: the default of a switch that lists every case throws it.</summary>
    public sealed class UnreachableException : Exception
    {
        /// <summary>Creates the exception.</summary>
        public UnreachableException()
        {
        }

        /// <summary>Creates the exception with a message.</summary>
        public UnreachableException(string message)
            : base(message)
        {
        }

        /// <summary>Creates the exception with a message and the exception that caused it.</summary>
        public UnreachableException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }
}
