namespace ScaffoldNet.Interfaces;

public interface IDotNetService
{
    Task NewSlnAsync(string name, string workingDir);
    Task NewProjectAsync(string type, string name, string outputPath, string workingDir);
    Task AddReferenceAsync(string projectPath, string referencePath, string workingDir);
    Task AddPackageAsync(string projectPath, string packageId, string workingDir);
    Task SlnAddAsync(string projectPath, string workingDir);
}