using Spectre.Console;

namespace ScaffoldNet.Interfaces;

public interface ITemplate
{
    string Name { get; }
    Task ExecuteAsync(string projectName, StatusContext ctx);
}