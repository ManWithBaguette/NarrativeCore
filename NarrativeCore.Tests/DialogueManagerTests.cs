using NarrativeCore;

namespace NarrativeCore.Tests;

public class DialogueManagerTests
{
    [Fact]
    public void Load_ValidScene_ReturnsSuccessfulResult()
    {
        DialogueManager manager = new DialogueManager();
        DialogueManager.DialogueResult result = manager.LoadScene("Fixtures/Scenes/01");
        Assert.True(result.Success);
    }
}