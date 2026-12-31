using Godot;

namespace TestGame.Game.Addons.ExportProperties;

[Tool]
public sealed partial class ExportProperties: EditorPlugin {
    private EditorExportPlugin? _exportPropertiesPlugin = null;
    
    public override void _EnterTree() {
        _exportPropertiesPlugin = new PropertiesExportPlugin();
        AddExportPlugin(_exportPropertiesPlugin);
    }
    
    public override void _ExitTree() {
        RemoveExportPlugin(_exportPropertiesPlugin);
        _exportPropertiesPlugin = null;
    }
}
