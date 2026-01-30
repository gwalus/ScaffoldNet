using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Templates;

public class MauiPragmaticTemplate(IDotNetService dotnet, IFileService files) : ITemplate
{
    public string Name => "MAUI Pragmatic (Core + Infra + MAUI)";

    public async Task ExecuteAsync(string projectName, StatusContext ctx)
    {
        var coreName = $"{projectName}.Core";
        var corePath = $"src/{coreName}";

        ctx.Status("Building Core...");
        await dotnet.NewProjectAsync("classlib", coreName, corePath, projectName);
        await dotnet.SlnAddAsync(corePath, projectName);
        await dotnet.AddPackageAsync(corePath, "CommunityToolkit.Mvvm", projectName);

        files.CreatePlaceholderClass(Path.Combine(projectName, corePath, "ViewModels"), $"{coreName}.ViewModels", "BaseViewModel", "public partial class BaseViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject {}");

        var infraName = $"{projectName}.Infrastructure";
        var infraPath = $"src/{infraName}";

        ctx.Status("Building Infrastructure...");
        await dotnet.NewProjectAsync("classlib", infraName, infraPath, projectName);
        await dotnet.SlnAddAsync(infraPath, projectName);
        await dotnet.AddReferenceAsync(infraPath, corePath, projectName);
        await dotnet.AddPackageAsync(infraPath, "Microsoft.EntityFrameworkCore.Sqlite", projectName);

        files.CreatePlaceholderClass(Path.Combine(projectName, infraPath, "Services"), $"{infraName}.Services", "ApiService", "public class ApiService {}");

        var mauiName = $"{projectName}.MAUI";
        var mauiPath = $"src/{mauiName}";

        ctx.Status("Building MAUI App...");
        await dotnet.NewProjectAsync("maui", mauiName, mauiPath, projectName);
        await dotnet.SlnAddAsync(mauiPath, projectName);
        await dotnet.AddReferenceAsync(mauiPath, corePath, projectName);
        await dotnet.AddReferenceAsync(mauiPath, infraPath, projectName);

        var unitTestName = $"{projectName}.UnitTests";
        var unitTestPath = $"tests/{unitTestName}";

        ctx.Status("Building Unit Tests...");
        await dotnet.NewProjectAsync("xunit", unitTestName, unitTestPath, projectName);
        await dotnet.SlnAddAsync(unitTestPath, projectName);
        await dotnet.AddReferenceAsync(unitTestPath, corePath, projectName);

        var intTestName = $"{projectName}.IntegrationTests";
        var intTestPath = $"tests/{intTestName}";

        ctx.Status("Building Integration Tests...");
        await dotnet.NewProjectAsync("xunit", intTestName, intTestPath, projectName);
        await dotnet.SlnAddAsync(intTestPath, projectName);
        await dotnet.AddReferenceAsync(intTestPath, infraPath, projectName);
        await dotnet.AddReferenceAsync(intTestPath, corePath, projectName);
    }
}