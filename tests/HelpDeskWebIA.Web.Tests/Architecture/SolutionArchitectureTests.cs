using System.Xml.Linq;

namespace HelpDeskWebIA.Web.Tests.Architecture;

public sealed class SolutionArchitectureTests
{
    [Fact]
    public void SolutionContainsExpectedProjectsAndReferences()
    {
        string solutionRoot = FindSolutionRoot();
        Dictionary<string, string[]> projectReferences = new()
        {
            [Path.Combine("src", "HelpDeskWebIA.Web", "HelpDeskWebIA.Web.csproj")] =
            [
                Path.Combine("..", "HelpDeskWebIA.Negocio", "HelpDeskWebIA.Negocio.csproj"),
                Path.Combine("..", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj"),
                Path.Combine("..", "HelpDeskWebIA.Datos", "HelpDeskWebIA.Datos.csproj")
            ],
            [Path.Combine("src", "HelpDeskWebIA.Negocio", "HelpDeskWebIA.Negocio.csproj")] =
            [Path.Combine("..", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj")],
            [Path.Combine("src", "HelpDeskWebIA.Datos", "HelpDeskWebIA.Datos.csproj")] =
            [
                Path.Combine("..", "HelpDeskWebIA.Negocio", "HelpDeskWebIA.Negocio.csproj"),
                Path.Combine("..", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj")
            ],
            [Path.Combine("src", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj")] = [],
            [Path.Combine("tests", "HelpDeskWebIA.Negocio.Tests", "HelpDeskWebIA.Negocio.Tests.csproj")] =
            [
                Path.Combine("..", "..", "src", "HelpDeskWebIA.Negocio", "HelpDeskWebIA.Negocio.csproj"),
                Path.Combine("..", "..", "src", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj")
            ],
            [Path.Combine("tests", "HelpDeskWebIA.Web.Tests", "HelpDeskWebIA.Web.Tests.csproj")] =
            [
                Path.Combine("..", "..", "src", "HelpDeskWebIA.Web", "HelpDeskWebIA.Web.csproj"),
                Path.Combine("..", "..", "src", "HelpDeskWebIA.Negocio", "HelpDeskWebIA.Negocio.csproj"),
                Path.Combine("..", "..", "src", "HelpDeskWebIA.Entidades", "HelpDeskWebIA.Entidades.csproj")
            ]
        };

        string[] actualSolutionProjects = XDocument.Load(Path.Combine(solutionRoot, "HelpDeskWebIA.slnx"))
            .Descendants("Project")
            .Select(project => ResolvePath(solutionRoot, GetProjectPath(project)))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        string[] expectedSolutionProjects = projectReferences.Keys
            .Select(path => ResolvePath(solutionRoot, path))
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        Assert.Equal(expectedSolutionProjects, actualSolutionProjects);

        foreach (KeyValuePair<string, string[]> project in projectReferences)
        {
            string projectPath = ResolvePath(solutionRoot, project.Key);
            string projectDirectory = Path.GetDirectoryName(projectPath)!;
            string[] actualReferences = XDocument.Load(projectPath)
                .Descendants("ProjectReference")
                .Select(reference => ResolvePath(projectDirectory, GetProjectPath(reference)))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();
            string[] expectedReferences = project.Value
                .Select(path => ResolvePath(projectDirectory, path))
                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                .ToArray();

            Assert.Equal(expectedReferences, actualReferences);
        }
    }

    private static string FindSolutionRoot()
    {
        DirectoryInfo? directory = new(AppContext.BaseDirectory);
        while (directory is not null && !File.Exists(Path.Combine(directory.FullName, "HelpDeskWebIA.slnx")))
        {
            directory = directory.Parent;
        }

        return directory?.FullName ?? throw new DirectoryNotFoundException("No se encontró HelpDeskWebIA.slnx.");
    }

    private static string GetProjectPath(XElement project)
    {
        return (string?)project.Attribute("Path")
            ?? (string?)project.Attribute("Include")
            ?? throw new InvalidOperationException("La referencia no contiene ruta de proyecto.");
    }

    private static string ResolvePath(string root, string relativePath)
    {
        string normalizedPath = relativePath
            .Replace('\\', Path.DirectorySeparatorChar)
            .Replace('/', Path.DirectorySeparatorChar);
        return Path.GetFullPath(Path.Combine(root, normalizedPath));
    }
}
