using Microsoft.Extensions.DependencyInjection;
using ScaffoldNet.Interfaces;
using ScaffoldNet.Services;
using ScaffoldNet.Templates;

namespace ScaffoldNet;

class Program
{
    static async Task Main(string[] args)
    {
        var services = new ServiceCollection();

        services.AddSingleton<IDotNetService, DotNetService>();
        services.AddSingleton<IFileService, FileService>();
        services.AddTransient<App>();

        services.AddTransient<ITemplate, MauiPragmaticTemplate>();
        services.AddTransient<ITemplate, MauiEnterpriseTemplate>();

        var serviceProvider = services.BuildServiceProvider();
        var app = serviceProvider.GetRequiredService<App>();

        await app.RunAsync();
    }
}