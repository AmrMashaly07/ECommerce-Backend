using System.Reflection;

namespace Domain;

public static class AssemblyReference
{
    private static readonly Assembly Assembly = typeof(AssemblyReference).Assembly;
}
