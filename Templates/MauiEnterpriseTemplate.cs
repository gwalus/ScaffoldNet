using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Templates;

public class MauiEnterpriseTemplate(IDotNetService dotnet, IFileService files) : ITemplate
{
    public string Name => "MAUI Enterprise (Domain + App + Infra + MAUI)";

    public async Task ExecuteAsync(string projectName, StatusContext ctx)
    {
        var domainName = $"{projectName}.Domain";
        var domainPath = $"src/{domainName}";

        ctx.Status("Building Domain...");
        await dotnet.NewProjectAsync("classlib", domainName, domainPath, projectName);
        await dotnet.SlnAddAsync(domainPath, projectName);
        files.CreatePlaceholderClass(Path.Combine(projectName, domainPath, "Entities"), $"{domainName}.Entities", "User", "public class User { public Guid Id { get; set; } }");

        var appName = $"{projectName}.Application";
        var appPath = $"src/{appName}";

        ctx.Status("Building Application...");
        await dotnet.NewProjectAsync("classlib", appName, appPath, projectName);
        await dotnet.SlnAddAsync(appPath, projectName);
        await dotnet.AddReferenceAsync(appPath, domainPath, projectName);
        await dotnet.AddPackageAsync(appPath, "CommunityToolkit.Mvvm", projectName);

        var infraName = $"{projectName}.Infrastructure";
        var infraPath = $"src/{infraName}";

        ctx.Status("Building Infrastructure...");
        await dotnet.NewProjectAsync("classlib", infraName, infraPath, projectName);
        await dotnet.SlnAddAsync(infraPath, projectName);
        await dotnet.AddReferenceAsync(infraPath, appPath, projectName);
        await dotnet.AddReferenceAsync(infraPath, domainPath, projectName);

        var mauiName = $"{projectName}.MAUI";
        var mauiPath = $"src/{mauiName}";

        ctx.Status("Building MAUI App...");
        await dotnet.NewProjectAsync("maui", mauiName, mauiPath, projectName);
        await dotnet.SlnAddAsync(mauiPath, projectName);
        await dotnet.AddReferenceAsync(mauiPath, appPath, projectName);
        await dotnet.AddReferenceAsync(mauiPath, infraPath, projectName);

        var unitTestName = $"{projectName}.UnitTests";
        var unitTestPath = $"tests/{unitTestName}";

        ctx.Status("Building Unit Tests...");
        await dotnet.NewProjectAsync("xunit", unitTestName, unitTestPath, projectName);
        await dotnet.SlnAddAsync(unitTestPath, projectName);
        await dotnet.AddReferenceAsync(unitTestPath, appPath, projectName);
        await dotnet.AddReferenceAsync(unitTestPath, domainPath, projectName);

        var intTestName = $"{projectName}.IntegrationTests";
        var intTestPath = $"tests/{intTestName}";

        ctx.Status("Building Integration Tests...");
        await dotnet.NewProjectAsync("xunit", intTestName, intTestPath, projectName);
        await dotnet.SlnAddAsync(intTestPath, projectName);
        await dotnet.AddReferenceAsync(intTestPath, infraPath, projectName);
        await dotnet.AddReferenceAsync(intTestPath, appPath, projectName);
    }
}