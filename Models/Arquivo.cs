namespace SecureFileCloud.Models;

public sealed class Arquivo
{
    public Guid Id { get; init; }

    public string NomeOriginal { get; init; } = string.Empty;

    public string NomeArmazenado { get; init; } = string.Empty;

    public string ContentType { get; init; } = "application/octet-stream";

    public long TamanhoEmBytes { get; init; }

    public DateTime DataEnvioUtc { get; init; }
}
