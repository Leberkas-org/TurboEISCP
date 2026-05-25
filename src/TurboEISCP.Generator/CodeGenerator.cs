using TurboEISCP.Generator.Catalog;
using TurboEISCP.Generator.Commands;
using TurboEISCP.Generator.Dispatch;
using TurboEISCP.Generator.Events;
using TurboEISCP.Generator.Reading;

namespace TurboEISCP.Generator;

internal static class CodeGenerator
{
    public static void Generate(string yamlPath, string outputDir)
    {
        var (specs, modelSets) = YamlReader.ReadFromFile(yamlPath);

        var commandsDir = Path.Combine(outputDir, "Commands");
        var eventsDir = Path.Combine(outputDir, "Events");

        Directory.CreateDirectory(commandsDir);
        Directory.CreateDirectory(eventsDir);

        var emitted = 0;

        foreach (var spec in specs)
        {
            var typeName = Naming.GetTypeName(spec.Name, spec.Zone);

            var commandCode = CommandEmitter.Emit(spec);
            File.WriteAllText(Path.Combine(commandsDir, $"{typeName}.g.cs"), commandCode);

            var eventCode = EventEmitter.Emit(spec);
            File.WriteAllText(Path.Combine(eventsDir, $"{typeName}Changed.g.cs"), eventCode);

            emitted++;
        }

        var parserCode = ParserEmitter.Emit(specs);
        File.WriteAllText(Path.Combine(eventsDir, "OnkyoEventParser.g.cs"), parserCode);

        var catalogCode = CatalogEmitter.Emit(specs, modelSets);
        File.WriteAllText(Path.Combine(outputDir, "CommandCatalog.g.cs"), catalogCode);

        Console.WriteLine($"Generated {emitted} command/event pairs + catalog + dispatcher in {outputDir}");
    }
}
