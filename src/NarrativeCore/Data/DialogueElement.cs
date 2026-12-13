using System.Text.Json.Serialization;

namespace NarrativeCore.Scripting;

public class DialogueElement
{
    [JsonPropertyOrder(1)]
    public string Text { get; set; } = "";
    [JsonPropertyOrder(98)]
    public Dictionary<string, string> CoreData { get; set; } = new();
    [JsonPropertyOrder(99)]
    public Dictionary<string, string> Metadata { get; set; } = new();

    public DialogueElement() {}

    public DialogueElement(DialogueElement original)
    {
        Text = original.Text;
        CoreData = new Dictionary<string, string>(original.CoreData);
        Metadata = new Dictionary<string, string>(original.Metadata);
    }
}