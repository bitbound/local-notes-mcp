using Microsoft.Extensions.Logging;

namespace Bitbound.LocalNotesMcp.Configuration;

public sealed record NotesOptions
{
  public required string VaultPath { get; init; }

  public bool ReadOnly { get; init; }

  public long MaxFileBytes { get; init; } = 1024 * 1024;

  public bool ZvecEnabled { get; init; }

  internal string ZvecCommand { get; init; } = "zg";

  public LogLevel LogLevel { get; init; } = LogLevel.Warning;

  public static NotesOptions FromEnvironment() => From(Environment.GetEnvironmentVariable);

  internal static NotesOptions From(Func<string, string?> get)
  {
    var vaultPath = Required(get, "LOCAL_NOTES_VAULT_PATH");
    if (!Path.IsPathFullyQualified(vaultPath))
    {
      throw new NotesConfigurationException("LOCAL_NOTES_VAULT_PATH must be an absolute path.");
    }

    return new NotesOptions
    {
      VaultPath = Path.GetFullPath(vaultPath),
      ReadOnly = GetBool(get, "LOCAL_NOTES_READ_ONLY", false),
      MaxFileBytes = GetLong(get, "LOCAL_NOTES_MAX_FILE_BYTES", 1024 * 1024, 1024, 64 * 1024 * 1024),
      ZvecEnabled = GetBool(get, "LOCAL_NOTES_ZVEC_ENABLED", false),
      LogLevel = GetLogLevel(get, "LOCAL_NOTES_LOG_LEVEL", LogLevel.Warning)
    };
  }

  private static string Required(Func<string, string?> get, string name)
  {
    var value = get(name);
    if (string.IsNullOrWhiteSpace(value))
    {
      throw new NotesConfigurationException($"{name} is required.");
    }

    return value.Trim();
  }

  private static bool GetBool(Func<string, string?> get, string name, bool fallback)
  {
    var value = get(name);
    if (string.IsNullOrWhiteSpace(value))
    {
      return fallback;
    }

    return value.Trim().ToLowerInvariant() switch
    {
      "true" or "1" or "yes" => true,
      "false" or "0" or "no" => false,
      _ => throw new NotesConfigurationException($"{name} must be true or false.")
    };
  }

  private static long GetLong(Func<string, string?> get, string name, long fallback, long min, long max)
  {
    var value = get(name);
    if (string.IsNullOrWhiteSpace(value))
    {
      return fallback;
    }

    if (!long.TryParse(value, out var parsed) || parsed < min || parsed > max)
    {
      throw new NotesConfigurationException($"{name} must be an integer between {min} and {max}.");
    }

    return parsed;
  }

  private static LogLevel GetLogLevel(Func<string, string?> get, string name, LogLevel fallback)
  {
    var value = get(name);
    if (string.IsNullOrWhiteSpace(value))
    {
      return fallback;
    }

    if (!Enum.TryParse<LogLevel>(value, ignoreCase: true, out var parsed) || !Enum.IsDefined(parsed))
    {
      throw new NotesConfigurationException($"{name} must be a log level such as Trace, Debug, Information, Warning, Error, or Critical.");
    }

    return parsed;
  }
}

public sealed class NotesConfigurationException(string message) : Exception(message);
