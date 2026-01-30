using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Templates;

public class MauiEnterpriseTemplate(IDotNetService dotnet, IFileService files) : ITemplate
{
    public string Name => "MAUI Enterprise (Domain + App + Infra + MAUI)";

    public async Task ExecuteAsync(ScaffoldOptions options, StatusContext ctx)
    {
        var root = options.TargetDirectory;
        var name = options.ProjectName;

        var domainName = $"{name}.Domain";
        var domainPath = $"src/{domainName}";

        ctx.Status("Building Domain...");
        await dotnet.NewProjectAsync("classlib", domainName, domainPath, root);
        await dotnet.SlnAddAsync(domainPath, root);
        files.CreatePlaceholderClass(Path.Combine(root, domainPath, "Entities"), $"{domainName}.Entities", "User", "public class User { public Guid Id { get; set; } }");

        var appName = $"{name}.Application";
        var appPath = $"src/{appName}";

        ctx.Status("Building Application...");
        await dotnet.NewProjectAsync("classlib", appName, appPath, root);
        await dotnet.SlnAddAsync(appPath, root);
        await dotnet.AddReferenceAsync(appPath, domainPath, root);
        await dotnet.AddPackageAsync(appPath, "CommunityToolkit.Mvvm", root);

        var infraName = $"{name}.Infrastructure";
        var infraPath = $"src/{infraName}";

        ctx.Status("Building Infrastructure...");
        await dotnet.NewProjectAsync("classlib", infraName, infraPath, root);
        await dotnet.SlnAddAsync(infraPath, root);
        await dotnet.AddReferenceAsync(infraPath, appPath, root);
        await dotnet.AddReferenceAsync(infraPath, domainPath, root);

        var mauiName = $"{name}.MAUI";
        var mauiPath = $"src/{mauiName}";

        ctx.Status("Building MAUI App...");
        await dotnet.NewProjectAsync("maui", mauiName, mauiPath, root);
        await dotnet.SlnAddAsync(mauiPath, root);
        await dotnet.AddReferenceAsync(mauiPath, appPath, root);
        await dotnet.AddReferenceAsync(mauiPath, infraPath, root);

        if (options.IncludeUnitTests)
        {
            var unitTestName = $"{name}.UnitTests";
            var unitTestPath = $"tests/{unitTestName}";

            ctx.Status("Building Unit Tests...");
            await dotnet.NewProjectAsync("xunit", unitTestName, unitTestPath, root);
            await dotnet.SlnAddAsync(unitTestPath, root);
            await dotnet.AddReferenceAsync(unitTestPath, appPath, root);
            await dotnet.AddReferenceAsync(unitTestPath, domainPath, root);
        }

        if (options.IncludeIntegrationTests)
        {
            var intTestName = $"{name}.IntegrationTests";
            var intTestPath = $"tests/{intTestName}";

            ctx.Status("Building Integration Tests...");
            await dotnet.NewProjectAsync("xunit", intTestName, intTestPath, root);
            await dotnet.SlnAddAsync(intTestPath, root);
            await dotnet.AddReferenceAsync(intTestPath, infraPath, root);
            await dotnet.AddReferenceAsync(intTestPath, appPath, root);
        }
    }
}