namespace NarrativeCore.Scripting;

public class Scene
{
    private readonly Dictionary<int, Branch> branches = new();
    public IReadOnlyDictionary<int, Branch> Branches => branches;

}