using System.IO;
using System.Xml;
using Godot;
using Godot.Collections;

namespace TestGame.Game.Addons.ExportProperties;

public sealed partial class PropertiesExportPlugin: EditorExportPlugin {
    private static readonly string GeneratedDirPath = ProjectSettings.GlobalizePath("res://.godot/exported/generated/");

    private static readonly string GeneratedPropsFile = Path.Combine(
        GeneratedDirPath,
        "Properties.Generated.props"
    );

    private static readonly XmlWriterSettings WriterSettings = new() {
        Indent = true,
        IndentChars = new(' ', 4),
        OmitXmlDeclaration = true
    };
    
    private readonly Array<Dictionary> _exportOptions = [
        new() {
            ["default_value"] = new Dictionary<string, string>(),
            ["option"] = new Dictionary {
                ["name"] = "dotnet/properties",
                ["type"] = (int) Variant.Type.Dictionary,
                ["hint"] = (int) PropertyHint.DictionaryType,
                ["hint_string"] = "String;String"
            }
        }
    ];

    public override Array<Dictionary> _GetExportOptions(EditorExportPlatform platform)
        => _exportOptions;

    public override string _GetName() => nameof(ExportProperties);

    public override void _ExportBegin(string[] features, bool isDebug, string path, uint flags) {
        Dictionary<string, string> properties = GetOption("dotnet/properties")
            .AsGodotDictionary<string, string>();

        if (properties.Count == 0)
            return;
        
        Directory.CreateDirectory(GeneratedDirPath);
        
        using XmlWriter writer = XmlWriter.Create(GeneratedPropsFile, WriterSettings);
        writer.WriteStartElement("Project");
        writer.WriteStartElement("PropertyGroup");

        foreach ((string key, string value) in properties)
            writer.WriteElementString(key, value);
            
        writer.WriteEndElement();
        writer.WriteEndElement();
    }

    public override void _ExportEnd() {
        if (!File.Exists(GeneratedPropsFile))
            return;
        File.Delete(GeneratedPropsFile);
    }
}
