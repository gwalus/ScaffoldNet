using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet;

public class App(IEnumerable<ITemplate> templates, IDotNetService dotnet, IFileService files)
{
    public async Task RunAsync()
    {
        AnsiConsole.Write(new FigletText("ScaffoldNet").LeftJustified().Color(Color.Blue));
        AnsiConsole.MarkupLine("[gray]v1.0 - Clean Architecture Generator[/]\n");

        var projectName = AnsiConsole.Ask<string>("What is the [green]Project Name[/]?");

        if (Directory.Exists(projectName))
        {
            AnsiConsole.MarkupLine($"[red]Error:[/] Directory {projectName} already exists.");
            return;
        }

        var templateChoices = templates.ToDictionary(t => t.Name, t => t);
        const string exitOption = "[[Exit]]";

        var choiceKey = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select Architecture:")
                .AddChoices(templateChoices.Keys.Append(exitOption)));

        if (choiceKey == exitOption) return;

        var selectedTemplate = templateChoices[choiceKey];

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync($"Scaffolding {projectName}...", async ctx =>
            {
                files.CreateDirectory(projectName);
                files.CreateDirectory(Path.Combine(projectName, "src"));
                files.CreateDirectory(Path.Combine(projectName, "tests"));

                ctx.Status("Creating Solution...");
                await dotnet.NewSlnAsync(projectName, projectName);

                await selectedTemplate.ExecuteAsync(projectName, ctx);
            });

        AnsiConsole.MarkupLine($"\n[bold green]Success![/] Project [cyan]{projectName}[/] created.");
    }
}