namespace NarrativeCore.Tests;

public class UnitTest1
{
    [Fact]
    public void Test1()
    {
        Program program = new Program();
        Assert.Equal(1, program.RunTests());
    }
}
