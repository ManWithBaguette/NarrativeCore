using System.Text.Json.Serialization;
using NarrativeCore.Results;

namespace NarrativeCore.Scripting;

public class Scene
{
    private readonly Dictionary<int, Branch> branches = new();
    public IReadOnlyDictionary<int, Branch> Branches => branches;

    public Scene() {}

    [JsonConstructor]
    public Scene(IReadOnlyDictionary<int, Branch> branches)
    {
        this.branches = new Dictionary<int, Branch>(branches);
    }

    public OperationResult SetBranch(int id, Branch branch)
    {
        if (branch == null)
            return OperationResult.Failure("Failure: Attempt to set branch to null", OperationErrorCode.InvalidBranch);
        branches[id] = branch;
        return OperationResult.Succeed();
    }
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