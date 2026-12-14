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
    public DialogueLine(string? speaker, IReadOnlyDictionary<int, DialogueElement>? choices)
    {
        Speaker = speaker is not null ? speaker : "";
        this.choices = new Dictionary<int, DialogueElement>(choices);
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