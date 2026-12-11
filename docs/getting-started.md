# Usage

NarrativeCore is designed to be used as a library within other C# projects. The primary way to use NarrativeCore is by importing its compiled DLL and interacting with its public API.

### Using NarrativeCore

1. Obtain the compiled NarrativeCore DLL.
2. Add its reference to your C# project.
3. Import the required NarrativeCore namespaces.
4. Create a dialogue script `.txt` following the scripting language guidelines.
5. Create a `ScriptCompiler` object and compile the dialogue script into a scene JSON file.
6. Create a `DialogueManager` object.
7. Register one or more compiled scene JSON files using `AddScene()`.
8. Load a registered scene using `LoadScene()` and manage dialogue progression through the `DialogueManager` API.

### Working with Multiple Scenes

NarrativeCore supports registering and storing multiple compiled scenes within a single `DialogueManager` instance.

Scenes can be registered individually or in batches. Each registered scene is assigned a name, which is subsequently used to load it.

```csharp
DialogueManager manager = new DialogueManager();

// Register individual scenes
manager.AddScene("Scenes/Chapter1.json", "Chapter1");
manager.AddScene("Scenes/Chapter2.json", "Chapter2");

// Load a previously registered scene
DialogueManager.DialogueResult result = manager.LoadScene("Chapter1");

if (!result.Success)
{
    Console.WriteLine(result.ErrorMessage);
    return;
}

// Switch to another registered scene
manager.LoadScene("Chapter2");
```

Alternatively, multiple scenes can be registered using a dictionary:

```csharp
Dictionary<string, string> scenes = new()
{
    { "Chapter1", "Scenes/Chapter1" },
    { "Chapter2", "Scenes/Chapter2" },
    { "Chapter3", "Scenes/Chapter3" }
};

manager.AddScene(scenes);
```

Scene registration and scene execution are separate operations. Registering a scene validates and stores its compiled JSON data without changing the currently active scene.

### Related Documentation

- [Scripting Language](scripting-language.md)
- [ScriptCompiler](api/script-compiler.md)
- [DialogueManager](api/dialogue-manager.md)
- [Save System](save-system.md)

### Working with the Repository

Cloning this repository is only necessary if you intend to:

- Build the NarrativeCore DLL yourself.
- Modify or extend the library's source code.
- Examine the internal implementation.
