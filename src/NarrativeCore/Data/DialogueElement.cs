using System.Text.Json.Serialization;
using NarrativeCore.Results;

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
        this.coreData = coreData != null ? new Dictionary<string, string>(coreData) : new Dictionary<string, string>();
        this.metaData = metaData != null ? new Dictionary<string, string>(metaData) : new Dictionary<string, string>();
    }

    public DialogueElement(DialogueElement original)
    {
        if (original == null)
            throw new ArgumentNullException("Exception: Attempt to copy null dialogue element");
        Text = original.Text;
        coreData = new Dictionary<string, string>(original.coreData);
        metaData = new Dictionary<string, string>(original.metaData);
    }

    public OperationResult SetText(string? text)
    {
        Text = text != null ? text : string.Empty;
        return OperationResult.Succeed();
    }
    public OperationResult AddCoreData(string key, string value)
    {
        if (key == null || value == null)
            return OperationResult.Failure("Failure: Attempt to add coredata with null key or value", OperationErrorCode.InvalidCoreData);
        coreData.Add(key, value);
        return OperationResult.Succeed();
    }
    
    public OperationResult AddMetaData(string key, string value)
    {
        if (key == null || value == null)
            return OperationResult.Failure("Failure: Attempt to add metadata with null key or value", OperationErrorCode.InvalidMetaData);
        metaData.Add(key, value);
        return OperationResult.Succeed();
    }
}