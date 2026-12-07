# NarrativeCore

NarrativeCore is a dialogue management and scripting library designed for game development. It provides a custom dialogue scripting format, a compiler that converts scripts into JSON scene data, and a dialogue manager that handles dialogue progression, branching, player choices, and conditional logic.

The library also includes a save data system that allows scripts to store, modify, and evaluate variables during runtime.

## Features

- **Custom Scripting Language:** Write dialogue and scene instructions in a human-readable format.
- **Script Compiler:** Converts dialogue scripts into structured JSON data.
- **Dialogue Management:** Handles dialogue progression, scene loading, and unloading.
- **Branching Dialogue:** Supports switching between dialogue branches and external script files.
- **Player Choices:** Supports multiple choices, each with its own metadata and conditions.
- **Conditional Dialogue:** Allows dialogue and choices to be conditionally displayed based on saved variables.
- **Dynamic Text:** Supports variable interpolation within dialogue text.
- **Save Data:** Stores and modifies runtime variables, including arithmetic operations and comparisons.
- **Event Notifications:** Provides events for scene loading, dialogue changes, choice updates, and dialogue completion.

## Installation & Distribution

| Package | Platform | Distribution |
|:---:|:---:|:---:|
| NarrativeCore | Standard C# Projects | NuGet |
| NarrativeCore | Godot (C#) | NuGet |
| NarrativeCore.Unity | Unity | GitHub Releases |

### Standard C# Projects

Install NarrativeCore through NuGet:

```bash
dotnet add package NarrativeCore
```

### Godot

For Godot .NET projects, install NarrativeCore through NuGet:

```bash
dotnet add package NarrativeCore
```

Refer to the Godot integration documentation for setup and usage instructions.

### Unity

Download `NarrativeCore.Unity.zip` from the [GitHub Releases](https://github.com/ManWithBaguette/NarrativeCore/releases) page.

1. Extract the downloaded ZIP archive.
2. Open your Unity project.
3. Open **Window → Package Manager**.
4. Click the `+` button and select **Install package from disk...**.
5. Navigate to the extracted package directory.
6. Select `package.json`.

The Unity package includes the required runtime assemblies and dependencies.

## Documentation

- [Getting Started](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/getting-started.md)
- [Scripting Language](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/scripting-language.md)
- [API Reference](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/api-reference.md)
- [Save System](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/save-system.md)
- [Unity Integration](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/integrations/unity.md)
- [Godot Integration](https://github.com/ManWithBaguette/NarrativeCore/blob/main/docs/integrations/godot.md)

## License

This project is licensed under the MIT License.

See the [LICENSE](LICENSE) file for details.
