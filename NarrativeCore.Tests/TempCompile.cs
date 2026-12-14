using NarrativeCore;

ScriptCompiler compiler = new();
Console.WriteLine("CompileTest");
ScriptCompiler.CompileResult result = compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/01_basic_dialogue", "NarrativeCore.Tests/Fixtures/Scenes/01");
compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/02_line_metadata", "NarrativeCore.Tests/Fixtures/Scenes/02");
compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/03_choices_and_choice_data", "NarrativeCore.Tests/Fixtures/Scenes/03");
compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/04_multiline_choice_text", "NarrativeCore.Tests/Fixtures/Scenes/04");
compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/05_fstring_text", "NarrativeCore.Tests/Fixtures/Scenes/05");
result = compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/06_branch_main", "NarrativeCore.Tests/Fixtures/Scenes/06");
compiler.Compile("NarrativeCore.Tests/Fixtures/Scripts/07_savedata", "NarrativeCore.Tests/Fixtures/Scenes/07");

if (!result.Success)
    Console.WriteLine(result.ErrorMessage);
