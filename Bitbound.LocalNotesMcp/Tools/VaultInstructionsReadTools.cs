using System.ComponentModel;
using Bitbound.LocalNotesMcp.Notes;
using ModelContextProtocol.Server;

namespace Bitbound.LocalNotesMcp.Tools;

[McpServerToolType]
public sealed class VaultInstructionsReadTools(NoteStore store)
{
  [McpServerTool(Name = "get_vault_instructions", ReadOnly = true, OpenWorld = false, Title = "Get vault instructions")]
  [Description("Read the vault's instructions file, INSTRUCTIONS.md at the vault root, which carries the layout and design-summary rules agents must follow before writing notes. Returns exists=false when the file is absent.")]
  public string GetVaultInstructions(CancellationToken cancellationToken = default)
  {
    return ToolJson.Serialize(store.GetInstructions());
  }
}
