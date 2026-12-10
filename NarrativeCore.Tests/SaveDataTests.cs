using NarrativeCore.Data;

namespace NarrativeCore.Tests;

public class SaveDataTests
{
    [Fact]
    public void Update_NewVariable_InitializesAndAssignsValue()
    {
        SaveData save = new();

        save.Update("health", "25");

        Assert.Equal("25", save.Data["health"]);
    }

    [Fact]
    public void Update_ExistingVariable_ReplacesNumericValue()
    {
        SaveData save = new();
        save.Update("health", "25");

        save.Update("health", "12.5");

        Assert.Equal("12.5", save.Data["health"]);
    }

    [Theory]
    [InlineData("+ 5", "15")]
    [InlineData("- 3", "7")]
    [InlineData("*2", "20")]
    [InlineData("/4", "2.5")]
    public void Update_ArithmeticOperation_UpdatesNumericValue(string operation, string expected)
    {
        SaveData save = new();
        save.Update("score", "10");

        save.Update("score", operation);

        Assert.Equal(expected, save.Data["score"]);
    }

    [Fact]
    public void Update_UnknownVariableWithArithmetic_UsesZeroAsInitialValue()
    {
        SaveData save = new();

        save.Update("score", "+5");

        Assert.Equal("5", save.Data["score"]);
    }

    [Fact]
    public void Update_StringValue_StoresString()
    {
        SaveData save = new();

        save.Update("player_name", "Nelson");

        Assert.Equal("Nelson", save.Data["player_name"]);
    }

    [Fact]
    public void Update_Dictionary_UpdatesMultipleValues()
    {
        SaveData save = new();
        Dictionary<string, string> values = new()
        {
            ["health"] = "20",
            ["player_name"] = "Nelson"
        };

        save.Update(values);

        Assert.Equal("20", save.Data["health"]);
        Assert.Equal("Nelson", save.Data["player_name"]);
    }

    [Theory]
    [InlineData("score > 5", true)]
    [InlineData("score >= 10", true)]
    [InlineData("score < 10", false)]
    [InlineData("score == 10", true)]
    [InlineData("score != 5", true)]
    public void Compare_NumericExpression_ReturnsExpectedResult(string expression, bool expected)
    {
        SaveData save = new();
        save.Update("score", "10");

        Assert.Equal(expected, save.Compare(expression));
    }

    [Theory]
    [InlineData("player_name == Nelson", true)]
    [InlineData("player_name != Nelson", false)]
    [InlineData("player_name == nelson", false)]
    public void Compare_StringExpression_IsCaseSensitive(string expression, bool expected)
    {
        SaveData save = new();
        save.Update("player_name", "Nelson");

        Assert.Equal(expected, save.Compare(expression));
    }

    [Fact]
    public void Compare_BooleanVariable_ReturnsTrueOnlyForTrueString()
    {
        SaveData save = new();
        save.Update("has_key", "true");

        Assert.True(save.Compare("has_key"));

        save.Update("has_key", "True");
        Assert.False(save.Compare("has_key"));
    }

    [Fact]
    public void Compare_InvalidExpression_ThrowsArgumentException()
    {
        SaveData save = new();

        Assert.Throws<ArgumentException>(() => save.Compare("score is high"));
    }

    [Fact]
    public void Compare_StringRelationalComparison_ThrowsArgumentException()
    {
        SaveData save = new();
        save.Update("player_name", "Nelson");

        Assert.Throws<ArgumentException>(() => save.Compare("player_name > Alex"));
    }

    [Fact]
    public void Update_DivisionByZero_ThrowsDivideByZeroException()
    {
        SaveData save = new();
        save.Update("score", "10");

        Assert.Throws<DivideByZeroException>(() => save.Update("score", "/0"));
    }
}
