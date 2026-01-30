using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Templates;

public class MauiPragmaticTemplate(IDotNetService dotnet, IFileService files) : ITemplate
{
    public string Name => "MAUI Pragmatic (Core + Infra + MAUI)";

    public async Task ExecuteAsync(ScaffoldOptions options, StatusContext ctx)
    {
        var root = options.TargetDirectory;
        var name = options.ProjectName;

        var coreName = $"{name}.Core";
        var corePath = $"src/{coreName}";

        ctx.Status("Building Core...");
        await dotnet.NewProjectAsync("classlib", coreName, corePath, root);
        await dotnet.SlnAddAsync(corePath, root);
        await dotnet.AddPackageAsync(corePath, "CommunityToolkit.Mvvm", root);

        files.CreatePlaceholderClass(Path.Combine(root, corePath, "ViewModels"), $"{coreName}.ViewModels", "BaseViewModel", "public partial class BaseViewModel : CommunityToolkit.Mvvm.ComponentModel.ObservableObject {}");

        var infraName = $"{name}.Infrastructure";
        var infraPath = $"src/{infraName}";

        ctx.Status("Building Infrastructure...");
        await dotnet.NewProjectAsync("classlib", infraName, infraPath, root);
        await dotnet.SlnAddAsync(infraPath, root);
        await dotnet.AddReferenceAsync(infraPath, corePath, root);
        await dotnet.AddPackageAsync(infraPath, "Microsoft.EntityFrameworkCore.Sqlite", root);

        files.CreatePlaceholderClass(Path.Combine(root, infraPath, "Services"), $"{infraName}.Services", "ApiService", "public class ApiService {}");

        var mauiName = $"{name}.MAUI";
        var mauiPath = $"src/{mauiName}";

        ctx.Status("Building MAUI App...");
        await dotnet.NewProjectAsync("maui", mauiName, mauiPath, root);
        await dotnet.SlnAddAsync(mauiPath, root);
        await dotnet.AddReferenceAsync(mauiPath, corePath, root);
        await dotnet.AddReferenceAsync(mauiPath, infraPath, root);

        if (options.IncludeUnitTests)
        {
            var unitTestName = $"{name}.UnitTests";
            var unitTestPath = $"tests/{unitTestName}";

            ctx.Status("Building Unit Tests...");
            await dotnet.NewProjectAsync("xunit", unitTestName, unitTestPath, root);
            await dotnet.SlnAddAsync(unitTestPath, root);
            await dotnet.AddReferenceAsync(unitTestPath, corePath, root);
        }

        if (options.IncludeIntegrationTests)
        {
            var intTestName = $"{name}.IntegrationTests";
            var intTestPath = $"tests/{intTestName}";

            ctx.Status("Building Integration Tests...");
            await dotnet.NewProjectAsync("xunit", intTestName, intTestPath, root);
            await dotnet.SlnAddAsync(intTestPath, root);
            await dotnet.AddReferenceAsync(intTestPath, infraPath, root);
            await dotnet.AddReferenceAsync(intTestPath, corePath, root);
        }
    }
}