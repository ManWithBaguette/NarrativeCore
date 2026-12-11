using System.Text.Json;
using NarrativeCore;

namespace NarrativeCore.Tests.IntegrationTests;

public class SaveLoadTests
{
    [Fact]
    public void LoadSave_ValidSaveFile_RestoresSaveData()
    {
        string path = Path.Combine(Path.GetTempPath(), $"narrativecore-save-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, """
        {
          "Data": {
            "coins": "42",
            "player_name": "Nelson"
          }
        }
        """);

        try
        {
            SaveManager manager = new();

            manager.LoadSave(path);

            Assert.Equal("42", manager.Current.Data["coins"]);
            Assert.Equal("Nelson", manager.Current.Data["player_name"]);
        }
        finally
        {
            File.Delete(path);
        }
    }

    [Fact]
    public void LoadSave_InvalidJson_ThrowsJsonException()
    {
        string path = Path.Combine(Path.GetTempPath(), $"narrativecore-save-{Guid.NewGuid():N}.json");
        File.WriteAllText(path, "{ invalid json }");

        try
        {
            SaveManager manager = new();

            Assert.Throws<JsonException>(() => manager.LoadSave(path));
        }
        finally
        {
            File.Delete(path);
        }
    }
}
