namespace UnnecessaryGuardGuard.Typing
{
    /// <summary>The family of an untyped carrier (spec 6). The read rules differ between the two.</summary>
    internal enum CarrierKind
    {
        /// <summary>Not a carrier.</summary>
        None = 0,

        /// <summary>object, dynamic, ValueType, Enum, Array, Delegate and the non-generic collections.</summary>
        ObjectLike = 1,

        /// <summary>JSON, XML and YAML documents and Utf8JsonReader.</summary>
        Document = 2,
    }
}
