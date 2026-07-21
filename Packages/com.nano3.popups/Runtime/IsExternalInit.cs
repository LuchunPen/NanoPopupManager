// Polyfill so C# 9 `init`-only setters compile on runtimes that predate .NET 5
// (Unity's .NET Standard 2.1 profile does not ship System.Runtime.CompilerServices.IsExternalInit).
// It is `internal`, so it stays scoped to this assembly and cannot clash with another copy elsewhere.
#if !NET5_0_OR_GREATER
namespace System.Runtime.CompilerServices
{
    internal static class IsExternalInit { }
}
#endif
