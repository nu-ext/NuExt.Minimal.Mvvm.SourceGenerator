using Minimal.Mvvm.SourceGenerator;

namespace NuExt.Minimal.Mvvm.SourceGenerator.Tests;

internal class RoslynCompatibilityTests
{
    // The generator is loaded by the compiler of the consuming SDK. Roslyn refuses analyzers built
    // against a newer compiler (CS9057), and the minimum supported SDK is .NET 10 (Roslyn 5.9).
    private static readonly Version MaxSupportedRoslynVersion = new(5, 9, 0, 0);

    [Test]
    public void GeneratorReferencesAtMostTheMinimumSupportedRoslyn()
    {
        var referenced = typeof(Generator).Assembly
            .GetReferencedAssemblies()
            .Where(reference => reference.Name is "Microsoft.CodeAnalysis" or "Microsoft.CodeAnalysis.CSharp")
            .ToArray();

        Assert.That(referenced, Is.Not.Empty);

        foreach (var reference in referenced)
        {
            Assert.That(reference.Version, Is.LessThanOrEqualTo(MaxSupportedRoslynVersion),
                $"{reference.Name} {reference.Version} is newer than the minimum supported Roslyn {MaxSupportedRoslynVersion}. " +
                "Raise the supported SDK baseline intentionally before bumping Microsoft.CodeAnalysis.");
        }
    }
}
