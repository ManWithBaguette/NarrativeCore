using NarrativeCore;

namespace NarrativeCore.Tests;

public class DialogueManagerTests
{
    [Fact]
    public void Load_ValidScene_ReturnsSuccessfulResult()
    {
        DialogueManager manager = new DialogueManager();
        string scenePath = GetScenePath("01");
        DialogueManager.DialogueResult result = manager.LoadScene(scenePath);
        Assert.True(result.Success);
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