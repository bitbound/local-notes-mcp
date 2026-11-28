using Bitbound.LocalNotesMcp.Configuration;

namespace Bitbound.LocalNotesMcp.Tests;

internal sealed class TempVault : IDisposable
{
  private readonly string _basePath;

  public TempVault(bool readOnly = false)
  {
    _basePath = Path.Combine(Path.GetTempPath(), "local-notes-mcp-tests", Guid.NewGuid().ToString("N"));
    Root = Path.Combine(_basePath, "vault");
    Directory.CreateDirectory(Root);

    Options = new NotesOptions
    {
      VaultPath = Root,
      ReadOnly = readOnly
    };
  }

  public string Root { get; }

  public NotesOptions Options { get; }

  public void Dispose()
  {
    try
    {
      Directory.Delete(_basePath, recursive: true);
    }
    catch (IOException)
    {
    }
    catch (UnauthorizedAccessException)
    {
    }
  }
}
