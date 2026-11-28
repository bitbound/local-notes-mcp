using Bitbound.LocalNotesMcp.Configuration;

namespace Bitbound.LocalNotesMcp.Tests;

public sealed class NotesOptionsTests
{
  [Fact]
  public void Missing_vault_path_is_rejected()
  {
    var error = Assert.Throws<NotesConfigurationException>(() =>
      NotesOptions.From(_ => null));

    Assert.Contains("LOCAL_NOTES_VAULT_PATH", error.Message);
  }

  [Fact]
  public void Relative_vault_path_is_rejected()
  {
    var error = Assert.Throws<NotesConfigurationException>(() =>
      NotesOptions.From(name => name == "LOCAL_NOTES_VAULT_PATH" ? "notes" : null));

    Assert.Contains("absolute", error.Message);
  }

  [Fact]
  public void Defaults_are_applied()
  {
    var path = Path.Combine(Path.GetTempPath(), "notes");

    var options = NotesOptions.From(name => name == "LOCAL_NOTES_VAULT_PATH" ? path : null);

    Assert.Equal(Path.GetFullPath(path), options.VaultPath);
    Assert.False(options.ReadOnly);
    Assert.False(options.ZvecEnabled);
    Assert.Equal(1024 * 1024, options.MaxFileBytes);
  }

  [Fact]
  public void Invalid_max_file_bytes_is_rejected()
  {
    var path = Path.Combine(Path.GetTempPath(), "notes");

    var error = Assert.Throws<NotesConfigurationException>(() =>
      NotesOptions.From(name => name switch
      {
        "LOCAL_NOTES_VAULT_PATH" => path,
        "LOCAL_NOTES_MAX_FILE_BYTES" => "many",
        _ => null
      }));

    Assert.Contains("LOCAL_NOTES_MAX_FILE_BYTES", error.Message);
  }
}
