# Bitbound.LocalNotesMcp

An MCP server for creating, reading, editing, and searching markdown notes in a plain folder. Notes stay as ordinary `.md` files on disk — no git repository, no remote, no background sync.

A folder-only sibling of [Bitbound.GitNotesMcp](https://github.com/bitbound/Bitbound.GitNotesMcp), for vaults that do not need versioning or cross-machine sync.

## Configuration

The server reads these environment variables at startup.

| Variable | Required | Default | Purpose |
| --- | --- | --- | --- |
| `LOCAL_NOTES_VAULT_PATH` | yes | | Absolute path to the notes folder. Created when missing. |
| `LOCAL_NOTES_READ_ONLY` | no | `false` | Register read tools only. |
| `LOCAL_NOTES_MAX_FILE_BYTES` | no | `1048576` | Maximum note size for reads and searches. |
| `LOCAL_NOTES_ZVEC_ENABLED` | no | `false` | Use `zg` for natural-language search. Requires zvec-grep on PATH. |
| `LOCAL_NOTES_LOG_LEVEL` | no | `Warning` | Minimum log level. Logs go to stderr. |

Startup creates the vault directory when it does not exist. Nothing else is required; the folder is the vault.

`.git` and `.zvec-grep` folders are skipped by list and search even if they appear inside the vault.

## Tools

| Tool | Access | Purpose |
| --- | --- | --- |
| `search_notes` | read | Text or regex search with line numbers, numbered context lines, and a hash for `edit_note`. Uses zvec-grep when configured. |
| `read_note` | read | Read a note, a heading section, or a line range. |
| `list_notes` | read | List notes with sizes and modified times. |
| `create_note` | write | Create a note, optionally replacing an existing one. |
| `edit_note` | write | Replace an exact string, with a stale-write hash check. |
| `append_note` | write | Append text and create the note if needed. |
| `move_note` | write | Move or rename a note. |
| `delete_note` | destructive | Delete a note. |
| `get_vault_instructions` | read | Read the vault's instructions file, `INSTRUCTIONS.md` at the vault root. |
| `set_vault_instructions` | write | Create or replace the instructions file, or clear it with empty content. |

`INSTRUCTIONS.md` is excluded from `list_notes` and `search_notes` results, and reads through `read_note`.

Write tools are not registered when `LOCAL_NOTES_READ_ONLY=true`.

## Semantic search

Set `LOCAL_NOTES_ZVEC_ENABLED=true` to search with [zvec-grep](https://github.com/zvec-ai/zvec-grep). The server finds `zg` on PATH, starts it as a stdio MCP child with `zg server --stdio` on the first natural-language search, and stops it when the server exits. Nothing leaves the machine, and no endpoint or token is involved.

The server builds the index itself. Before the first natural-language search it runs `zg index <vault>` once per process, so a fresh vault needs no setup. Indexing uses the default local embedding model, which zvec-grep downloads to `~/.zvec-grep/models` on first use, and zvec-grep refreshes an existing index in the background as you search.

Regex and case-sensitive searches always use the built-in keyword search. If `zg` is missing, indexing fails, or the search fails, the call falls back to keyword search and reports the reason in `fallbackReason`.

## Build and test

```dotnetcli
dotnet build Bitbound.LocalNotesMcp.slnx
dotnet run --project Tests/Bitbound.LocalNotesMcp.Tests/Bitbound.LocalNotesMcp.Tests.csproj
```

## Run

```dotnetcli
dnx Bitbound.LocalNotesMcp
```

MCP client entry:

```json
{
  "mcpServers": {
    "local-notes": {
      "command": "dnx",
      "args": ["Bitbound.LocalNotesMcp"],
      "env": {
        "LOCAL_NOTES_VAULT_PATH": "C:/absolute/path/to/notes"
      }
    }
  }
}
```

## Local publish

Both scripts pack into `NUGET_LOCAL_SOURCE` when set, otherwise `~/.nuget/local-packages`, and bump the patch version from the highest package already there.

```powershell
./publish-local.ps1
```

```bash
./publish-local.sh
```

The local folder is registered as the `bitbound-local` NuGet source.
