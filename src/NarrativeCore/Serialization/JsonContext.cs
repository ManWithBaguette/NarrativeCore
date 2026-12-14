using System.Text.Json.Serialization;
using NarrativeCore.Scripting;
using NarrativeCore.Data;

namespace NarrativeCore.Serialization;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(Scene))]
[JsonSerializable(typeof(Branch))]
[JsonSerializable(typeof(DialogueLine))]
[JsonSerializable(typeof(DialogueElement))]
public partial class JsonContext : JsonSerializerContext
{
}