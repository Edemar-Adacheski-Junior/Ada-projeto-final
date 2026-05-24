namespace SecureFileCloud.Configuracoes;

public sealed class SegurancaOptions
{
    public string NomeCabecalhoToken { get; set; } = "X-Token-Acesso";

    public string TokenDeAcesso { get; set; } = "secure-file-cloud-token";
}
