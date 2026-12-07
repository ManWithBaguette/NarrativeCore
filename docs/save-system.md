# Save System
NarrativeCore includes a save data system that allows developers to store, modify, and evaluate variables during dialogue execution. 
These variables can be used to track player decisions, character relationships, story progression, and other runtime information.

The save system consists of two main components:
- **SaveData:** Stores runtime variables and provides methods for modifying and evaluating them.
- **SaveManager:** Handles serialization and deserialization of save data, allowing variables to be persisted between sessions.

## Overview
The save system stores variables as key-value pairs, where both the key and value are strings.
```csharp
SaveData save = new SaveData();

save.Update("affection", "10");
save.Update("playerName", "Alex");
```
Variables can contain either numerical or string values. 
Numerical values support arithmetic operations, while comparisons can be used to evaluate conditions.

## Using Save Data with DialogueManager
DialogueManager automatically maintains a SaveData instance by default.
```csharp
DialogueManager dialogue = new DialogueManager();
```
Alternatively, an existing SaveData instance can be supplied through the constructor:
```csharp
SaveData save = new SaveData();
DialogueManager dialogue = new DialogueManager(save);
```
An existing save instance can also be assigned or replaced using SetSaveData().
```csharp
dialogue.SetSaveData(save);
```
To replace the current save data with a new, empty instance, use:
```csharp
dialogue.RemoveSaveData();
```
## Updating Variables Through Dialogue
Variables can be modified directly through dialogue and choice metadata.

For example:
```
Nelson: Hello.
  anger: +5
```
When the player advances past the dialogue line, its metadata is applied to the associated SaveData instance.

Metadata can also be attached to individual choices:
```
Nelson: What should we do?
    choice:
        choice-1: Stay here
            anger: +5
        choice-2: Leave
            anger: -5
```
When a choice is selected and the dialogue manager advances, the selected choice's metadata is applied.

This allows player decisions to modify variables without requiring manual updates through C#.

### Conditional Dialogue
Saved variables can be used to control whether dialogue lines or choices are available.

This is done using the precondition metadata flag.
```
Nelson: I remember what you did.
    precondition: anger >= 10
```
The dialogue manager evaluates the condition against the current save data. 
If the condition evaluates to false, the dialogue line is skipped.

The same functionality is supported for individual choices:
```
Nelson: What would you like?
    choice:
        choice-1: Special option
            precondition: anger >= 10
        choice-2: Normal option
```
Choices whose preconditions evaluate to false are excluded from the available choices.

See [SaveData](api/save-data.md) for supported comparison expressions.

### Dynamic Text

Saved variables can also be inserted into dialogue text using f-string syntax.
```
Nelson: $"Your current affection is {affection}.
```
Variables enclosed in curly braces are replaced with their corresponding values when the dialogue line is loaded.

If a variable does not exist in the save data, its placeholder is left unchanged.

### Saving and Loading

NarrativeCore provides SaveManager to serialize and deserialize SaveData instances using JSON.
```csharp
SaveManager manager = new SaveManager();

manager.Current.Update("affection", "15");
manager.WriteSave();
```
To load previously saved data:
```csharp
manager.LoadSave("SaveFile.json");
```
The loaded data becomes available through the Current property.

See [SaveManager](api/save-manager.md) for more information about save file operations.
