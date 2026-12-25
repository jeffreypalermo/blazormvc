// Polyfills for trim/AOT annotations that are unavailable on netstandard2.1.
// The C# compiler only recognizes these attributes by namespace and name, so
// defining them here lets the source use real annotations on every TFM.
#if NETSTANDARD
namespace System.Diagnostics.CodeAnalysis
{
    [AttributeUsage(AttributeTargets.All)]
    internal sealed class DynamicallyAccessedMembersAttribute : Attribute
    {
        public DynamicallyAccessedMembersAttribute(DynamicallyAccessedMemberTypes memberTypes) { }
    }

    [AttributeUsage(AttributeTargets.All)]
    internal sealed class RequiresUnreferencedCodeAttribute : Attribute
    {
        public RequiresUnreferencedCodeAttribute(string message) { }
        public string? Message { get; set; }
        public string? Url { get; set; }
    }

    [AttributeUsage(AttributeTargets.All)]
    internal sealed class RequiresDynamicCodeAttribute : Attribute
    {
        public RequiresDynamicCodeAttribute(string message) { }
        public string? Message { get; set; }
        public string? Url { get; set; }
    }

    [Flags]
    internal enum DynamicallyAccessedMemberTypes
    {
        None = 0,
        PublicParameterlessConstructor = 1,
        PublicMethods = 2,
        PublicProperties = 4,
        PublicFields = 8,
        NonPublicMethods = 16,
        NonPublicProperties = 32,
        NonPublicFields = 64,
        NestedTypes = 128,
        All = -1
    }
}
#endif