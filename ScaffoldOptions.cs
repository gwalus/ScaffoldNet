namespace ScaffoldNet;

public record ScaffoldOptions(
    string ProjectName,
    string TargetDirectory,
    bool IncludeUnitTests,
    bool IncludeIntegrationTests
);