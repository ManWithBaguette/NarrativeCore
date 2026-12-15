using System.Text.Json.Serialization;
using NarrativeCore.Results;

namespace NarrativeCore.Scripting;

public class Scene
{
    private readonly Dictionary<int, Branch> branches = new();
    public IReadOnlyDictionary<int, Branch> Branches => branches;
    private int lineCount = 0;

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
        if (!branches.ContainsKey(id))
            return OperationResult.Failure("Failure: Attempt to set nonexistent branch", OperationErrorCode.InvalidBranch);
        branches[id] = branch;
        return OperationResult.Succeed();
    }
    public OperationResult AddBranch(Branch branch)
    {
        if (branch == null)
            return OperationResult.Failure("Failure: Attempt to add null branch to scene", OperationErrorCode.InvalidBranch);
        branches.Add(lineCount, branch);
        lineCount ++;
        return OperationResult.Succeed();
    }
    public OperationResult RemoveBranch(int id)
    {
        if (!branches.ContainsKey(id))
            return OperationResult.Failure("Failure: Attempt to remove nonexistent branch from scene", OperationErrorCode.InvalidBranch);
        branches.Remove(id);
        return OperationResult.Succeed();
    }
}