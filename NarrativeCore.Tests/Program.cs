using NarrativeCore;
namespace NarrativeCore.Tests;
public class Program{
int MAX_ITERATIONS = 100;

public ScriptCompiler compiler = new ScriptCompiler();
public DialogueManager manager = new DialogueManager();

public int RunTests()
{
    if (!Test_01())
        return 1;
    if (!Test_02())
        return 1;
    if (!Test_03())
        return 1;
    if (!Test_04())
        return 1;
    if (!Test_05())
        return 1;
    if (!Test_06())
        return 1;
    if (!Test_07())
        return 1;
    return 0;
}

bool Test_01()
{
    if (!InitializeTest(1))
        return false;
    
    while (manager.DialogueState != State.End)
    {
        Console.WriteLine(manager.CurrentLine.Speaker);
        DialogueManager.DialogueResult result = manager.Advance();
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_01 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_01 Success");
    return true;
}

bool Test_02()
{
    if (!InitializeTest(2))
        return false;

    while (manager.DialogueState != State.End)
    {
        Console.WriteLine(manager.CurrentLine.Text);
        DialogueManager.DialogueResult result = manager.Advance();
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_02 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_02 Success");
    return true;
}

bool Test_03()
{
    if (!InitializeTest(3))
        return false;
    
    while (manager.DialogueState != State.End)
    {
        DialogueManager.DialogueResult result = manager.Advance();
        if (manager.DialogueState == State.Choice)
        {
            result = IterateThroughChoice();
        }
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_03 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_03 Success");
    return true;
}

bool Test_04()
{
    if (!InitializeTest(4))
        return false;
    
    while (manager.DialogueState != State.End)
    {
        DialogueManager.DialogueResult result = manager.Advance();
        if (manager.DialogueState == State.Choice)
        {
            result = IterateThroughChoice();
        }
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_04 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_04 Success");
    return true;
}

bool Test_05()
{
    if (!InitializeTest(5))
        return false;
    
    while (manager.DialogueState != State.End)
    {
        DialogueManager.DialogueResult result = manager.Advance();
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_05 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_05 Success");
    return true;
}

bool Test_06()
{
    if (!InitializeTest(6))
        return false;
    
    while (manager.DialogueState != State.End)
    {
        DialogueManager.DialogueResult result = manager.Advance();
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_06 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_06 Success");
    return true;
}

bool Test_07()
{
    if (!InitializeTest(7))
        return false;
    
    // manager = new DialogueManager(new SaveData());
    // manager.LoadScene("tests/scenes/07.json");
    while (manager.DialogueState != State.End)
    {
        Console.WriteLine(manager.CurrentLine.Text);
        DialogueManager.DialogueResult result = manager.Advance();
        if (!result.Success)
        {   
            Console.WriteLine("\nTest_07 Failure");
            Console.WriteLine(result.ErrorMessage);
            return false;
        }
    }
    Console.WriteLine("Test_07 Success");
    return true;
}

DialogueManager.DialogueResult IterateThroughChoice()
{
    int choiceBranch = manager.CurrentBranch;
    int choiceLine = manager.CurrentLineNum;
    int choiceCount = manager.Choices.Count;
    var choiceKeys = manager.Choices.Keys.ToList();

    foreach (int choiceKey in choiceKeys)
    {
        int iterations = 0;

        manager.SetLine(choiceBranch, choiceLine);
        DialogueManager.DialogueResult selection = manager.SelectChoice(choiceKey);

        if (!selection.Success)
            return selection;

        while (manager.DialogueState != State.End)
        {
            if (iterations++ > MAX_ITERATIONS)
            {
                throw new Exception($"Dialogue path failed to terminate:\nBranch: {choiceBranch}\nLine: {choiceLine}\nChoice Number: {choiceKey}");
            }
            manager.Advance();
            if (manager.DialogueState == State.Choice)
            {
                DialogueManager.DialogueResult result = IterateThroughChoice();

                if (!result.Success)
                    return result;
            }
        }
        Console.WriteLine($"{choiceBranch}:{choiceLine} Choice: {choiceKey} Successfully reached end");
    }
    return new DialogueManager.DialogueResult(true);
}

bool InitializeTest(int test)
{
    string scriptPath;
    string scenePath;
    switch (test)
    {
        case 1:
            scriptPath = "tests/scripts/01_basic_dialogue.txt";
            scenePath = "tests/scenes/01";
            break;

        case 2:
            scriptPath = "tests/scripts/02_line_metadata.txt";
            scenePath = "tests/scenes/02";
            break;

        case 3:
            scriptPath = "tests/scripts/03_choices_and_choice_data.txt";
            scenePath = "tests/scenes/03";
            break;

        case 4:
            scriptPath = "tests/scripts/04_multiline_choice_text.txt";
            scenePath = "tests/scenes/04";
            break;

        case 5:
            scriptPath = "tests/scripts/05_fstring_text.txt";
            scenePath = "tests/scenes/05";
            break;

        case 6:
            scriptPath = "tests/scripts/06_branch_main.txt";
            scenePath = "tests/scenes/06";
            break;

        case 7:
            scriptPath = "tests/scripts/07_savedata.txt";
            scenePath = "tests/scenes/07";
            break;

        default:
            Console.WriteLine("Invalid Test");
            return false;
    }

    Console.WriteLine($"\nRunning Test_0{test}");

    ScriptCompiler.CompileResult compileResult = compiler.Compile(scriptPath, scenePath);

    if (!compileResult.Success)
    {
        Console.WriteLine($"{compileResult.ErrorMessage}");
        return false;
    }

    DialogueManager.DialogueResult dialogueResult = manager.LoadScene(scenePath);

    if (!dialogueResult.Success)
    {
        Console.WriteLine($"{dialogueResult.ErrorMessage}");
        return false;
    }
    return true;
}
}