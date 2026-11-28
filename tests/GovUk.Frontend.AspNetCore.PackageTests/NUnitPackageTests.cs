using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using GovUk.Frontend.AspNetCore.PackageTests.Infrastructure;

namespace GovUk.Frontend.AspNetCore.PackageTests;

/// <summary>
/// Consuming the NUnit constraints package.
/// </summary>
public class NUnitPackageTests(PackageTestContext context)
{
    private const string ValueFormattersAttribute = "GovUk.Frontend.AspNetCore.Testing.NUnit.GovUkValueFormattersAttribute";

    [Fact]
    public async Task Project_ReferencingPackage_FindsConstraintsOnHasWithoutAUsingAndRegistersFormatters()
    {
        // The fixture uses Has.NoErrorSummary with no using for its namespace, so it only compiles if the package's
        // buildTransitive props add the global using.
        var project = FixtureProject.CreateNUnitTestLibrary(context, nameof(Project_ReferencingPackage_FindsConstraintsOnHasWithoutAUsingAndRegistersFormatters));

        var result = await project.BuildAsync();

        result.AssertSucceeded();
        Assert.All(project.TargetFrameworks, tfm => Assert.Contains(ValueFormattersAttribute, GetAssemblyAttributeTypes(project.AssemblyPathFor(tfm))));
    }

    [Fact]
    public async Task Project_RemovingTheAssemblyAttribute_DoesNotRegisterFormatters()
    {
        var project = FixtureProject.CreateNUnitTestLibrary(context, nameof(Project_RemovingTheAssemblyAttribute_DoesNotRegisterFormatters));
        File.WriteAllText(
            project.PathTo("Directory.Build.targets"),
            $"""
            <Project>
              <ItemGroup>
                <AssemblyAttribute Remove="{ValueFormattersAttribute}" />
              </ItemGroup>
            </Project>
            """);

        var result = await project.BuildAsync();

        result.AssertSucceeded();
        Assert.All(project.TargetFrameworks, tfm => Assert.DoesNotContain(ValueFormattersAttribute, GetAssemblyAttributeTypes(project.AssemblyPathFor(tfm))));
    }

    private static string[] GetAssemblyAttributeTypes(string assemblyPath)
    {
        using var stream = File.OpenRead(assemblyPath);
        using var pe = new PEReader(stream);
        var reader = pe.GetMetadataReader();

        return reader.GetAssemblyDefinition().GetCustomAttributes()
            .Select(h => reader.GetCustomAttribute(h).Constructor)
            .Where(c => c.Kind == HandleKind.MemberReference)
            .Select(c => reader.GetMemberReference((MemberReferenceHandle)c).Parent)
            .Where(p => p.Kind == HandleKind.TypeReference)
            .Select(p => reader.GetTypeReference((TypeReferenceHandle)p))
            .Select(t => $"{reader.GetString(t.Namespace)}.{reader.GetString(t.Name)}")
            .ToArray();
    }
}
