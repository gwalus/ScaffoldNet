using Spectre.Console;

namespace ScaffoldNet.Interfaces;

public interface ITemplate
{
    string Name { get; }
    Task ExecuteAsync(ScaffoldOptions options, StatusContext ctx);
}