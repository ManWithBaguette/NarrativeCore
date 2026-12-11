namespace NarrativeCore.Tests;

public class ScriptCompilerTests
{
    [Fact]
    public void Compile_ValidScript_WritesJsonScene()
    {
        string outputPath = GetTemporaryOutputPath();

        try
        {
            ScriptCompiler compiler = new();
            ScriptCompiler.CompileResult result = compiler.Compile(GetScriptPath("01_basic_dialogue"), outputPath);

            Assert.True(result.Success, result.ErrorMessage);
            Assert.True(File.Exists(outputPath + ".json"));

            DialogueManager manager = new();
            DialogueManager.DialogueResult loadResult = manager.LoadSceneFromFile(outputPath);
            Assert.True(loadResult.Success, loadResult.ErrorMessage);
            Assert.Equal("Narrator", manager.CurrentLine.Speaker);
            Assert.Equal("The room is quiet.", manager.CurrentLine.Text);
        }
        finally
        {
            DeleteTemporaryOutput(outputPath);
        }
    }

    [Fact]
    public void Compile_MultilineDialogue_CombinesTextIntoOneLine()
    {
        string outputPath = GetTemporaryOutputPath();

        try
        {
            ScriptCompiler compiler = new();
            ScriptCompiler.CompileResult result = compiler.Compile(GetScriptPath("01_basic_dialogue"), outputPath);
            Assert.True(result.Success, result.ErrorMessage);

            DialogueManager manager = new();
            Assert.True(manager.LoadSceneFromFile(outputPath).Success);
            Assert.True(manager.Advance().Success);

            Assert.Equal(
                "I think someone was here. The window is still open. There are footprints near the desk.",
                manager.CurrentLine.Text);
        }
        finally
        {
            DeleteTemporaryOutput(outputPath);
        }
    }

    [Fact]
    public void Compile_ScriptWithChoices_PreservesChoiceTextsAndMetadata()
    {
        string outputPath = GetTemporaryOutputPath();

        try
        {
            ScriptCompiler compiler = new();
            ScriptCompiler.CompileResult result = compiler.Compile(GetScriptPath("03_choices_and_choice_data"), outputPath);

            Assert.True(result.Success, result.ErrorMessage);

            DialogueManager manager = new();
            DialogueManager.DialogueResult loadResult = manager.LoadSceneFromFile(outputPath);
            Assert.True(loadResult.Success, loadResult.ErrorMessage);
            Assert.Equal(State.Choice, manager.DialogueState);
            Assert.Equal(3, manager.Choices.Count);
            Assert.Equal("Enter the forest", manager.Choices[1].Text);
            Assert.Equal("has_map", manager.Choices[1].Metadata["extra"]);
        }
        finally
        {
            DeleteTemporaryOutput(outputPath);
        }
    }

    [Fact]
    public void Compile_MissingScript_ReturnsFailure()
    {
        string missingScript = Path.Combine(Path.GetTempPath(), $"missing-{Guid.NewGuid():N}");
        string outputPath = GetTemporaryOutputPath();

        ScriptCompiler compiler = new();
        ScriptCompiler.CompileResult result = compiler.Compile(missingScript, outputPath);

        Assert.False(result.Success);
        Assert.NotNull(result.ErrorMessage);
        DeleteTemporaryOutput(outputPath);
    }

    private static string GetScriptPath(string scriptName)
    {
        return Path.Combine(AppContext.BaseDirectory, "Fixtures", "Scripts", scriptName);
    }

    private static string GetTemporaryOutputPath()
    {
        return Path.Combine(Path.GetTempPath(), $"narrativecore-scene-{Guid.NewGuid():N}");
    }

    private static void DeleteTemporaryOutput(string outputPath)
    {
        string jsonPath = outputPath + ".json";
        if (File.Exists(jsonPath))
        {
            File.Delete(jsonPath);
        }
    }
}
