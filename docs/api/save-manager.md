# SaveManager

`SaveManager` handles the persistence of NarrativeCore save data by serializing and deserializing `SaveData` instances using JSON.

It provides a centralized way to access the current save data and write or load it from a save file.

## Properties

### `Current`

```csharp
public SaveData Current { get; set; }
```

Stores the currently active `SaveData` instance managed by the `SaveManager`.

- **Type:** `SaveData`
- **Default:** A new, empty `SaveData` instance.

Variables can be accessed and modified through this property.

```csharp
SaveManager manager = new SaveManager();

manager.Current.Update("affection", "10");
manager.Current.Update("playerName", "Alex");
```

## Methods

### `WriteSave()`

```csharp
public void WriteSave()
```

Serializes the current `SaveData` instance into JSON and writes it to `SaveFile.json`.

The file is created in the application's current working directory. If the file already exists, its contents are overwritten.

**Example:**

```csharp
SaveManager manager = new SaveManager();

manager.Current.Update("affection", "15");
manager.Current.Update("playerName", "Alex");

manager.WriteSave();
```

The resulting JSON file contains the serialized save data.

### `LoadSave(string path)`

```csharp
public void LoadSave(string path)
```

Reads the save file and deserializes its contents into a `SaveData` instance, replacing the current value of `Current`.

**Parameters:**

| Parameter | Type | Description |
|---|---|---|
| `path` | `string` | Intended path to the save file. |

**Example:**

```csharp
SaveManager manager = new SaveManager();

manager.LoadSave("SaveFile.json");

Console.WriteLine(manager.Current.Data["affection"]);
```

**Important:** In the current implementation, the `path` parameter is not used. The method always reads from `SaveFile.json` in the application's current working directory.

## Example Usage

The following example demonstrates creating save data, modifying variables, writing a save file, and loading it again.

```csharp
SaveManager manager = new SaveManager();

// Update save data
manager.Current.Update("affection", "15");
manager.Current.Update("playerName", "Alex");

// Write the save file
manager.WriteSave();

// Load the saved data
manager.LoadSave("SaveFile.json");

// Access loaded variables
Console.WriteLine(manager.Current.Data["affection"]);
Console.WriteLine(manager.Current.Data["playerName"]);
```

## Notes

- Save data is serialized using `System.Text.Json`.
- The current implementation uses a fixed filename: `SaveFile.json`.
- Writing a save overwrites the existing file.
- Loading a save replaces the current `SaveData` instance.
- File operations use the application's current working directory.
- File access and JSON deserialization exceptions are not currently handled internally.
