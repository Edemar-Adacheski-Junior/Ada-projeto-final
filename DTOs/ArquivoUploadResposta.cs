using SecureFileCloud.Models;

namespace SecureFileCloud.DTOs;

public sealed class ArquivoUploadResposta
{
    public Guid Id { get; init; }

    public string NomeOriginal { get; init; } = string.Empty;

    public long TamanhoEmBytes { get; init; }

    public DateTime DataEnvioUtc { get; init; }

    public string RotaDownload { get; init; } = string.Empty;

    public static ArquivoUploadResposta Criar(Arquivo arquivo, string rotaDownload)
    {
        return new ArquivoUploadResposta
        {
            Id = arquivo.Id,
            NomeOriginal = arquivo.NomeOriginal,
            TamanhoEmBytes = arquivo.TamanhoEmBytes,
            DataEnvioUtc = arquivo.DataEnvioUtc,
            RotaDownload = rotaDownload
        };
    }
}
