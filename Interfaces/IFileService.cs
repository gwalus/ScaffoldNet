namespace ScaffoldNet.Interfaces;

public interface IFileService
{
    void CreateDirectory(string path);
    void CreatePlaceholderClass(string rootPath, string namespaceName, string className, string content);
}