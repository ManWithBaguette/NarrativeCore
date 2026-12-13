using System.Text.Json.Serialization;
using NarrativeCore.Results;

namespace NarrativeCore.Scripting;

public class Branch
{
    private readonly Dictionary<int, DialogueLine> lines = new();
    public IReadOnlyDictionary<int, DialogueLine> Lines => lines;

    public Branch()
    {
        lines = new();
    }

    [JsonConstructor]
    public Branch(IReadOnlyDictionary<int, DialogueLine> lines)
    {
        this.lines = new Dictionary<int, DialogueLine>(lines);
    }

    public OperationResult AddLine(int id, DialogueLine line)
    {   
        lines.Add(id, line);
        return OperationResult.Succeed();
    }
    
    public OperationResult RemoveLine(int id)
    {
        lines.Remove(id);
        return OperationResult.Succeed();
    }
}