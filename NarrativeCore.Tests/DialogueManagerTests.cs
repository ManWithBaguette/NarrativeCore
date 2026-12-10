namespace NarrativeCore.Tests;

public class DialogueManagerTests
{
    [Fact]
    public void Load_ValidScene_ReturnsSuccessfulResult()
    {
        DialogueManager manager = new();
        DialogueManager.DialogueResult result = manager.LoadScene(GetScenePath("01"));

        Assert.True(result.Success, result.ErrorMessage);
        Assert.Equal(State.Dialogue, manager.DialogueState);
        Assert.Equal("Narrator", manager.CurrentLine.Speaker);
        Assert.Equal("The room is quiet.", manager.CurrentLine.Text);
    }

    [Fact]
    public void Load_MissingScene_ReturnsFileNotFound()
    {
        DialogueManager manager = new();
        DialogueManager.DialogueResult result = manager.LoadScene(GetScenePath("DoesNotExist"));

        Assert.False(result.Success);
        Assert.Equal(DialogueError.FileNotFound, result.Error);
    }

    public static string GetScenePath(string sceneName)
    {
        return Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "Scenes",
            sceneName
        );
    }
}