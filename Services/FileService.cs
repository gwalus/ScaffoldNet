using ScaffoldNet.Interfaces;

namespace ScaffoldNet.Services;

public class FileService : IFileService
{
    public void CreateDirectory(string path)
    {
        Directory.CreateDirectory(path);
    }

    public void CreatePlaceholderClass(string rootPath, string namespaceName, string className, string content)
    {
        var fullPath = Path.Combine(rootPath, $"{className}.cs");
        var dir = Path.GetDirectoryName(fullPath);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir!);
        }

        var finalContent = $"namespace {namespaceName};\n\n{content}";
        File.WriteAllText(fullPath, finalContent);
    }
}