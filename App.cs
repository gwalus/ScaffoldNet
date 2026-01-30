using Spectre.Console;
using ScaffoldNet.Interfaces;

namespace ScaffoldNet;

public class App(IEnumerable<ITemplate> templates, IDotNetService dotnet, IFileService files)
{
    public async Task RunAsync()
    {
        AnsiConsole.Write(new FigletText("ScaffoldNet").LeftJustified().Color(Color.Blue));
        AnsiConsole.MarkupLine("[gray]v1.1 - Clean Architecture Generator[/]\n");

        var projectName = AnsiConsole.Ask<string>("What is the [green]Project Name[/]?");

        var currentDir = Directory.GetCurrentDirectory();
        var fullPath = Path.Combine(currentDir, projectName);

        if (Directory.Exists(fullPath))
        {
            AnsiConsole.MarkupLine($"[red]Error:[/] Directory {fullPath} already exists.");
            return;
        }

        var templateChoices = templates.ToDictionary(t => t.Name, t => t);
        const string exitOption = "[[Exit]]";

        var choiceKey = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("Select Architecture:")
                .AddChoices(templateChoices.Keys.Append(exitOption)));

        if (choiceKey == exitOption) return;

        var selectedTests = AnsiConsole.Prompt(
            new MultiSelectionPrompt<string>()
                .Title("Which tests to generate?")
                .NotRequired()
                .PageSize(10)
                .AddChoices(["Unit Tests", "Integration Tests"]));

        var options = new ScaffoldOptions(
            ProjectName: projectName,
            TargetDirectory: fullPath,
            IncludeUnitTests: selectedTests.Contains("Unit Tests"),
            IncludeIntegrationTests: selectedTests.Contains("Integration Tests")
        );

        var selectedTemplate = templateChoices[choiceKey];

        await AnsiConsole.Status()
            .Spinner(Spinner.Known.Dots)
            .StartAsync($"Scaffolding {projectName}...", async ctx =>
            {
                files.CreateDirectory(options.TargetDirectory);
                files.CreateDirectory(Path.Combine(options.TargetDirectory, "src"));

                if (options.IncludeUnitTests || options.IncludeIntegrationTests)
                {
                    files.CreateDirectory(Path.Combine(options.TargetDirectory, "tests"));
                }

                ctx.Status("Creating Solution...");
                await dotnet.NewSlnAsync(options.ProjectName, options.TargetDirectory);

                await selectedTemplate.ExecuteAsync(options, ctx);
            });

        AnsiConsole.MarkupLine($"\n[bold green]Success![/] Project created at:");
        AnsiConsole.MarkupLine($"[yellow]{options.TargetDirectory}[/]");
    }
}