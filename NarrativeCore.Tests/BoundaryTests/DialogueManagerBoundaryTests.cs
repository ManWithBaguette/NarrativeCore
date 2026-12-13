// using NarrativeCore;
// using NarrativeCore.Scripting;

// namespace NarrativeCore.Tests.BoundaryTests;

// public class DialogueManagerBoundaryTests
// {
//     [Fact]
//     public void ValidateScene_NullScene_ReturnsInvalidScene()
//     {
//         DialogueManager manager = new();
//         DialogueManager.DialogueResult result = manager.ValidateScene(null);
//         Assert.False(result.Success);
//         Assert.Equal(DialogueError.InvalidScene, result.Error);
//     }

//     [Fact]
//     public void ValidateScene_MissingInitialBranch_ReturnsInvalidScene()
//     {
//         DialogueManager manager = new();
//         Scene scene = new()
//         {
//             [1] = new Branch { [0] = new DialogueLine() }
//         };

//         DialogueManager.DialogueResult result = manager.ValidateScene(scene);
//         Assert.False(result.Success);
//         Assert.Equal(DialogueError.InvalidScene, result.Error);
//     }

//     [Fact]
//     public void ValidateScene_MissingInitialLine_ReturnsInvalidScene()
//     {
//         DialogueManager manager = new();
//         Dictionary<int, Dictionary<int, DialogueLine>> scene = new()
//         {
//             [0] = new Dictionary<int, DialogueLine>()
//         };

//         DialogueManager.DialogueResult result = manager.ValidateScene(scene);
//         Assert.False(result.Success);
//         Assert.Equal(DialogueError.InvalidScene, result.Error);
//     }

//     [Fact]
//     public void ValidateScene_NullBranch_ReturnsInvalidScene()
//     {
//         DialogueManager manager = new();
//         Dictionary<int, Dictionary<int, DialogueLine>> scene = new()
//         {
//             [0] = new Dictionary<int, DialogueLine> { [0] = new DialogueLine() },
//             [1] = null!
//         };

//         DialogueManager.DialogueResult result = manager.ValidateScene(scene);
//         Assert.False(result.Success);
//         Assert.Equal(DialogueError.InvalidScene, result.Error);
//         Assert.Equal(1, result.Branch);
//     }

//     [Fact]
//     public void ValidateScene_NullLine_ReturnsInvalidScene()
//     {
//         DialogueManager manager = new();
//         Dictionary<int, Dictionary<int, DialogueLine>> scene = new()
//         {
//             [0] = new Dictionary<int, DialogueLine>
//             {
//                 [0] = new DialogueLine(),
//                 [1] = null!
//             }
//         };

//         DialogueManager.DialogueResult result = manager.ValidateScene(scene);
//         Assert.False(result.Success);
//         Assert.Equal(DialogueError.InvalidScene, result.Error);
//         Assert.Equal(0, result.Branch);
//         Assert.Equal(1, result.Line);
//     }
// }
