using SecureFileCloud.Models;

namespace SecureFileCloud.DTOs;

public sealed class ArquivoResumoResposta
{
    public Guid Id { get; init; }

    public string NomeOriginal { get; init; } = string.Empty;

    public long TamanhoEmBytes { get; init; }

    public DateTime DataEnvioUtc { get; init; }

    public static ArquivoResumoResposta Criar(Arquivo arquivo)
    {
        return new ArquivoResumoResposta
        {
            Id = arquivo.Id,
            NomeOriginal = arquivo.NomeOriginal,
            TamanhoEmBytes = arquivo.TamanhoEmBytes,
            DataEnvioUtc = arquivo.DataEnvioUtc
        };
    }
}
