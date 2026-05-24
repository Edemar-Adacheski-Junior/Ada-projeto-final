namespace SecureFileCloud.Configuracoes;

public sealed class ArmazenamentoOptions
{
    public string PastaStorage { get; set; } = "Storage";

    public long TamanhoMaximoBytes { get; set; } = 5 * 1024 * 1024;
}
