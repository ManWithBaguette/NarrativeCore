using System.Text.Json.Serialization;

namespace NarrativeCore.Scripting;

public class DialogueElement
{
    [JsonPropertyOrder(1)]
    public string Text { get; private set; } = "";

    private readonly Dictionary<string, string> coreData = new();
    private readonly Dictionary<string, string> metaData = new();

    [JsonPropertyOrder(98)]
    public IReadOnlyDictionary<string, string> CoreData => coreData;
    [JsonPropertyOrder(99)]
    public IReadOnlyDictionary<string, string> MetaData => metaData;

    public DialogueElement() {}

    [JsonConstructor]
    public DialogueElement(string? text, IReadOnlyDictionary<string, string>? coreData, IReadOnlyDictionary<string, string>? metaData)
    {
        Text = text is not null ? text : "";
        this.coreData = new Dictionary<string, string>(coreData);
        this.metaData = new Dictionary<string, string>(metaData);
    }

    public DialogueElement(DialogueElement original)
    {
        Text = original.Text;
        coreData = new Dictionary<string, string>(original.coreData);
        metaData = new Dictionary<string, string>(original.metaData);
    }

    public void SetText(string text)
    {
        Text = text;
    }
    public void AddCoreData(string key, string value)
    {
        coreData.Add(key, value);
    }
    
    public void AddMetaData(string key, string value)
    {
        metaData.Add(key, value);
    }
}