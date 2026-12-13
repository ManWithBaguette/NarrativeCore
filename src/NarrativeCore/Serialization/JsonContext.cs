using System.Text.Json.Serialization;
using NarrativeCore.Scripting;
using NarrativeCore.Data;

namespace NarrativeCore.Serialization;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(Dictionary<int, DialogueLine>))]
[JsonSerializable(typeof(Dictionary<int, Dictionary<int, DialogueLine>>))]
[JsonSerializable(typeof(Scene))]
[JsonSerializable(typeof(Branch))]
public partial class JsonContext : JsonSerializerContext
{
}