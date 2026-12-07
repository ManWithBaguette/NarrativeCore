using System.Text.Json;
using NarrativeCore.Data;
using NarrativeCore.Serialization;
namespace NarrativeCore;

public class SaveManager
{
    public SaveData Current { get; set; } = new();
    public void WriteSave() // Consider changing string path to int, etc. decide on how files are written (local folder, etc.) maybe overload
    {
        string json = JsonSerializer.Serialize(Current, JsonContext.Default.SaveData);
        File.WriteAllText($"SaveFile.json", json);
    }

    public void LoadSave(string path)
    {
        string json = File.ReadAllText(path);
        Current = JsonSerializer.Deserialize(json, JsonContext.Default.SaveData) ?? throw new JsonException("Failed to deserialize save data.");
    }

}