using System.Text.Json.Serialization;
using NarrativeCore.Results;

namespace NarrativeCore.Scripting;

public class Branch
{
    private readonly Dictionary<int, DialogueLine> lines = new();
    public IReadOnlyDictionary<int, DialogueLine> Lines => lines;

    public Branch() {}

    [JsonConstructor]
    public Branch(IReadOnlyDictionary<int, DialogueLine>? lines)
    {
        this.lines = lines != null ? new Dictionary<int, DialogueLine>(lines) : new Dictionary<int, DialogueLine>();
    }

    public OperationResult AddLine(int id, DialogueLine line)
    {   
        if (line == null)
            return OperationResult.Failure("Failure: Attempt to add null line to branch", OperationErrorCode.InvalidLine);
        lines.Add(id, line);
        return OperationResult.Succeed();
    }
    
    public OperationResult RemoveLine(int id)
    {
        if (!lines.Remove(id))
            return OperationResult.Failure("Failure: Attempt to remove nonexistent line", OperationErrorCode.InvalidLine);
        return OperationResult.Succeed();
    }
}