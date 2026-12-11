namespace NarrativeCore.Tests;

public class DialogueManagerTests
{
    [Fact]
    public void Load_ValidScene_ReturnsSuccessfulResult()
    {
        DialogueManager manager = new();
        DialogueManager.DialogueResult result = manager.LoadSceneFromFile(GetScenePath("01"));

        Assert.True(result.Success, result.ErrorMessage);
        Assert.Equal(State.Dialogue, manager.DialogueState);
        Assert.Equal("Narrator", manager.CurrentLine.Speaker);
        Assert.Equal("The room is quiet.", manager.CurrentLine.Text);
    }

    [Fact]
    public void Load_MissingScene_ReturnsFileNotFound()
    {
        DialogueManager manager = new();
        DialogueManager.DialogueResult result = manager.LoadSceneFromFile(GetScenePath("DoesNotExist"));

        Assert.False(result.Success);
        Assert.Equal(DialogueError.FileNotFound, result.Error);
    }

    [Fact]
    public void Load_InvalidJson_ReturnsInvalidJson()
    {
        string path = Path.Combine(Path.GetTempPath(), $"narrativecore-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, "{ invalid json }");

        try
        {
            DialogueManager manager = new();
            DialogueManager.DialogueResult result = manager.LoadSceneFromFile(path);

            Assert.False(result.Success);
            Assert.Equal(DialogueError.InvalidJson, result.Error);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void Advance_ValidScene_ProgressesThroughDialogueAndEnds()
    {
        DialogueManager manager = new();
        Assert.True(manager.LoadSceneFromFile(GetScenePath("01")).Success);

        DialogueManager.DialogueResult secondLine = manager.Advance();
        Assert.True(secondLine.Success, secondLine.ErrorMessage);
        Assert.Equal(1, manager.CurrentLineNum);
        Assert.Equal("Nelson", manager.CurrentLine.Speaker);

        DialogueManager.DialogueResult thirdLine = manager.Advance();
        Assert.True(thirdLine.Success, thirdLine.ErrorMessage);
        Assert.Equal(2, manager.CurrentLineNum);
        Assert.Equal("Bobby", manager.CurrentLine.Speaker);

        DialogueManager.DialogueResult last = manager.Advance();
        Assert.True(last.Success, last.ErrorMessage);
        Assert.Equal(State.Last, manager.DialogueState);

        DialogueManager.DialogueResult end = manager.Advance();
        Assert.True(end.Success, end.ErrorMessage);
        Assert.Equal(State.End, manager.DialogueState);
    }

    [Fact]
    public void Load_SceneWithPreconditions_SkipsLinesWhenConditionIsFalse()
    {
        DialogueManager manager = new();

        DialogueManager.DialogueResult loadResult = manager.LoadSceneFromFile(GetScenePath("02"));
        Assert.True(loadResult.Success, loadResult.ErrorMessage);
        Assert.Equal("The old library is unusually quiet.", manager.CurrentLine.Text);
        Assert.Equal("true", manager.saveData!.Data["has_key"]);

        DialogueManager.DialogueResult firstAdvance = manager.Advance();
        Assert.True(firstAdvance.Success, firstAdvance.ErrorMessage);
        Assert.Equal("I found a note on the table.", manager.CurrentLine.Text);
        Assert.Equal("false", manager.saveData.Data["has_key"]);

        DialogueManager.DialogueResult secondAdvance = manager.Advance();
        Assert.True(secondAdvance.Success, secondAdvance.ErrorMessage);
        Assert.Equal(State.Last, manager.DialogueState);
    }

    [Fact]
    public void SelectChoice_OutsideChoiceState_ReturnsIllegalState()
    {
        DialogueManager manager = new();
        Assert.True(manager.LoadSceneFromFile(GetScenePath("01")).Success);

        DialogueManager.DialogueResult result = manager.SelectChoice(1);

        Assert.False(result.Success);
        Assert.Equal(DialogueError.IllegalState, result.Error);
    }

    [Fact]
    public void SelectChoice_ValidChoice_StoresSelectionAndAdvances()
    {
        DialogueManager manager = new();
        Assert.True(manager.LoadSceneFromFile(GetScenePath("03")).Success);
        Assert.Equal(State.Choice, manager.DialogueState);
        Assert.Equal(3, manager.Choices.Count);

        DialogueManager.DialogueResult selection = manager.SelectChoice(1);
        Assert.True(selection.Success, selection.ErrorMessage);
        Assert.NotNull(manager.CurrentChoice);
        Assert.Equal("Enter the forest", manager.CurrentChoice.Text);

        DialogueManager.DialogueResult advance = manager.Advance();
        Assert.True(advance.Success, advance.ErrorMessage);
        Assert.Equal(State.Dialogue, manager.DialogueState);
        Assert.Equal(1, manager.CurrentLineNum);
        Assert.Equal("You have made your decision.", manager.CurrentLine.Text);
        Assert.Equal("has_map", manager.saveData!.Data["extra"]);
    }

    [Fact]
    public void SelectChoice_UnavailableChoice_ReturnsInvalidChoice()
    {
        DialogueManager manager = new();
        Assert.True(manager.LoadSceneFromFile(GetScenePath("03")).Success);

        DialogueManager.DialogueResult result = manager.SelectChoice(99);

        Assert.False(result.Success);
        Assert.Equal(DialogueError.InvalidChoice, result.Error);
    }

    [Fact]
    public void Advance_ChoiceWithoutSelection_ReturnsIllegalState()
    {
        DialogueManager manager = new();
        Assert.True(manager.LoadSceneFromFile(GetScenePath("03")).Success);

        DialogueManager.DialogueResult result = manager.Advance();

        Assert.False(result.Success);
        Assert.Equal(DialogueError.IllegalState, result.Error);
    }

    [Fact]
    public void AddScene_ValidScene_ReturnsSuccess()
    {
        DialogueManager manager = new();

        DialogueManager.DialogueResult result = manager.AddScene(GetScenePath("01"));
        Assert.True(result.Success);
        Assert.Single(manager.Scenes);
        Assert.True(manager.Scenes.ContainsKey("Scene0"));
    }

    public static string GetScenePath(string sceneName)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Scenes", sceneName);
    }
}