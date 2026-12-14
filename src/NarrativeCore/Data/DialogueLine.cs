using System.Text.Json.Serialization;

namespace NarrativeCore.Scripting;

public class DialogueLine : DialogueElement
{
    [JsonPropertyOrder(0)]
    public string Speaker { get; private set; } = "";
    private readonly Dictionary<int, DialogueElement> choices = new();

    [JsonPropertyOrder(100)]
    public IReadOnlyDictionary<int, DialogueElement> Choices => choices;

    public DialogueLine() {}

    [JsonConstructor]
    public DialogueLine(string? speaker, string? text, IReadOnlyDictionary<string, string>? coreData, IReadOnlyDictionary<string, string>? metaData, IReadOnlyDictionary<int, DialogueElement>? choices) : base(text, coreData, metaData)
    {
        Speaker = speaker != null ? speaker : "";
        this.choices = choices != null ? new Dictionary<int, DialogueElement>(choices) : new Dictionary<int, DialogueElement>();
    }

    public DialogueLine(DialogueLine original) : base(original)
    {
        Speaker = original.Speaker;
        choices = original.Choices.ToDictionary(choice => choice.Key, choice => new DialogueElement(choice.Value));
    }

    public void SetSpeaker(string name)
    {
        Speaker = name;
    }

    public void AddChoice(DialogueElement choice)
    {
        choices.Add(choices.Count, choice);
    }

}