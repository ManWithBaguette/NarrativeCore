namespace NarrativeCore.Scripting;

public class Branch
{
    private readonly Dictionary<int, DialogueLine> lines = new();
    public IReadOnlyDictionary<int, DialogueLine> Lines => lines;
}