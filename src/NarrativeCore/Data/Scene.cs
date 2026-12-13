using NarrativeCore.Results;

namespace NarrativeCore.Scripting;

public class Scene
{
    private readonly Dictionary<int, Branch> branches = new();
    public IReadOnlyDictionary<int, Branch> Branches => branches;

    public OperationResult AddBranch(int id, Branch branch)
    {
        branches.Add(id, branch);
        return OperationResult.Succeed();
    }
    public OperationResult RemoveBranch(int id)
    {
        branches.Remove(id);
        return OperationResult.Succeed();
    }
}