
using NarrativeCore;

namespace NarrativeCore.Tests.IntegrationTests;

public class ScriptTraversalTests
{
    [Theory]
    [InlineData("01")]
    [InlineData("02")]
    [InlineData("03")]
    [InlineData("04")]
    [InlineData("05")]
    [InlineData("06")]
    [InlineData("07")]
    public void ExecuteScene_EachFixtureCanReachEnd(string sceneName)
    {
        DialogueManager manager = LoadSceneFromFile(sceneName);

        AdvanceToEnd(manager);

        Assert.Equal(State.End, manager.DialogueState);
    }

    [Theory]
    [InlineData("03", 1)]
    [InlineData("03", 2)]
    [InlineData("03", 3)]
    [InlineData("04", 1)]
    [InlineData("04", 2)]
    public void ExecuteScene_EachChoiceCanBeSelectedAndReachEnd(
        string sceneName, int choiceNumber)
    {
        DialogueManager manager = LoadSceneFromFile(sceneName);

        Assert.Equal(State.Choice, manager.DialogueState);
        Assert.Contains(choiceNumber, manager.Choices.Keys);

        DialogueManager.DialogueResult selection =
            manager.SelectChoice(choiceNumber);

        Assert.True(selection.Success, selection.ErrorMessage);
        Assert.NotNull(manager.CurrentChoice);

        AdvanceToEnd(manager);

        Assert.Equal(State.End, manager.DialogueState);
    }

    private static DialogueManager LoadSceneFromFile(string sceneName)
    {
        string scenePath = Path.Combine(
            AppContext.BaseDirectory,
            "Fixtures",
            "Scenes",
            sceneName);

        DialogueManager manager = new();
        DialogueManager.DialogueResult result =
            manager.LoadSceneFromFile(scenePath);

        Assert.True(result.Success, result.ErrorMessage);
        return manager;
    }

    private static void AdvanceToEnd(DialogueManager manager)
    {
        const int maxIterations = 100;

        for (int iteration = 0;
             manager.DialogueState != State.End;
             iteration++)
        {
            Assert.True(
                iteration < maxIterations,
                $"Dialogue did not reach the End state within " +
                $"{maxIterations} iterations. " +
                $"Current state: {manager.DialogueState}; " +
                $"branch: {manager.CurrentBranch}; " +
                $"line: {manager.CurrentLineNum}.");

            if (manager.DialogueState == State.Choice &&
                manager.CurrentChoice == null)
            {
                int firstAvailableChoice = manager.Choices.Keys.Min();

                DialogueManager.DialogueResult selection =
                    manager.SelectChoice(firstAvailableChoice);

                Assert.True(selection.Success, selection.ErrorMessage);
            }

            DialogueManager.DialogueResult advance = manager.Advance();
            Assert.True(advance.Success, advance.ErrorMessage);
        }
    }
}
