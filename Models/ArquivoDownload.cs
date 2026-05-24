namespace SecureFileCloud.Models;

public sealed class ArquivoDownload
{
    public ArquivoDownload(Arquivo dadosArquivo, byte[] conteudo)
    {
        DadosArquivo = dadosArquivo;
        Conteudo = conteudo;
    }

    public Arquivo DadosArquivo { get; }

    public byte[] Conteudo { get; }
}
