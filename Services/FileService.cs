using ScaffoldNet.Interfaces;

public class FileService : IFileService
{
    public void CreateDirectory(string path)
    {
        Directory.CreateDirectory(path);
    }

    public void CreateFile(string path, string content)
    {
        var dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir!);
        }
        File.WriteAllText(path, content);
    }

    public void CreatePlaceholderClass(string rootPath, string namespaceName, string className, string content)
    {
        var fullPath = Path.Combine(rootPath, $"{className}.cs");
        var finalContent = $"namespace {namespaceName};\n\n{content}";
        CreateFile(fullPath, finalContent);
    }
}
