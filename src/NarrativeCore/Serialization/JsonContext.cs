using System.Text.Json.Serialization;
using NarrativeCore.Scripting;
using NarrativeCore.Data;

namespace NarrativeCore.Serialization;

[JsonSourceGenerationOptions(WriteIndented = true)]
[JsonSerializable(typeof(SaveData))]
[JsonSerializable(typeof(Scene))]
[JsonSerializable(typeof(Branch))]
public partial class JsonContext : JsonSerializerContext
{
}