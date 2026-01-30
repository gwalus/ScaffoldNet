using CliWrap;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Services
{
    public class DotNetService : IDotNetService
    {
        private const string TargetFramework = "net10.0";

        public async Task NewSlnAsync(string name, string workingDir)
        {
            await RunAsync("new sln -n " + name, workingDir);
        }

        public async Task NewProjectAsync(string type, string name, string outputPath, string workingDir)
        {
            await RunAsync($"new {type} -n {name} -o {outputPath} -f {TargetFramework}", workingDir);
        }

        public async Task SlnAddAsync(string projectPath, string workingDir)
        {
            await RunAsync($"sln add {projectPath}", workingDir);
        }

        public async Task AddReferenceAsync(string projectPath, string referencePath, string workingDir)
        {
            await RunAsync($"add {projectPath} reference {referencePath}", workingDir);
        }

        public async Task AddPackageAsync(string projectPath, string packageId, string workingDir)
        {
            await RunAsync($"add {projectPath} package {packageId}", workingDir);
        }

        private async Task RunAsync(string arguments, string workingDir)
        {
            await Cli.Wrap("dotnet")
                .WithArguments(arguments)
                .WithWorkingDirectory(workingDir)
                .ExecuteAsync();
        }
    }
}