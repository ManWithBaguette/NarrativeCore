# NarrativeCore for Unity

**NarrativeCore** is a dialogue management and scripting library designed for game development. It provides a scripting system for creating, compiling, and managing interactive dialogue, branching narratives, and player choices.

This package provides Unity compatibility for NarrativeCore.

## Installation

### Option 1: GitHub Releases

1. Visit the [NarrativeCore Releases](https://github.com/ManWithBaguette/NarrativeCore/releases) page.
2. Download `NarrativeCore.Unity.zip` from the desired release.
3. Extract the ZIP archive.
4. Open your Unity project.
5. Open **Window → Package Manager**.
6. Click the `+` button and select **Install package from disk...**.
7. Navigate to the extracted package directory and select `package.json`.

### Option 2: Local Package

If you have cloned the NarrativeCore repository:

1. Open your Unity project.
2. Open **Window → Package Manager**.
3. Click the `+` button.
4. Select **Install package from disk...**.
5. Navigate to `src/Unity/com.manwithbaguette.narrativecore/package.json`.

## Package Contents

The package includes the following assemblies:

| Assembly | Description |
|---|---|
| `NarrativeCore.dll` | Core NarrativeCore library |
| `System.Text.Json.dll` | JSON serialization |
| `System.Text.Encodings.Web.dll` | Text encoding support |
| `Microsoft.Bcl.AsyncInterfaces.dll` | Asynchronous interface support |
| `System.Runtime.CompilerServices.Unsafe.dll` | Runtime compatibility support |

All required dependencies are bundled with the package. No separate manual DLL installation is required.

## Usage

After installation, NarrativeCore can be referenced from your Unity C# scripts.

Refer to the main [NarrativeCore repository](https://github.com/ManWithBaguette/NarrativeCore) for API documentation, scripting language syntax, examples, and usage instructions.

## Compatibility

The package targets Unity projects compatible with its included .NET Standard 2.1 assemblies.

Compatibility may vary depending on the Unity version and scripting runtime configuration.

## License

NarrativeCore is distributed under the [MIT License](https://github.com/ManWithBaguette/NarrativeCore/blob/main/LICENSE).

Third-party dependencies retain their respective licenses.
