using Microsoft.Extensions.Options;
using SecureFileCloud.Configuracoes;
using SecureFileCloud.Models;
using SecureFileCloud.Repositorios;

namespace SecureFileCloud.Services;

public sealed class ArmazenamentoArquivoService : IArmazenamentoArquivoService
{
    private readonly string _pastaStorage;
    private readonly INomeSeguroService _nomeSeguroService;
    private readonly IRepositorioArquivos _repositorioArquivos;

    public ArmazenamentoArquivoService(
        IWebHostEnvironment ambiente,
        IOptions<ArmazenamentoOptions> armazenamentoOptions,
        INomeSeguroService nomeSeguroService,
        IRepositorioArquivos repositorioArquivos)
    {
        _nomeSeguroService = nomeSeguroService;
        _repositorioArquivos = repositorioArquivos;
        _pastaStorage = Path.Combine(ambiente.ContentRootPath, armazenamentoOptions.Value.PastaStorage);

        Directory.CreateDirectory(_pastaStorage);
    }

    public async Task<Arquivo> SalvarAsync(IFormFile arquivo, CancellationToken cancellationToken)
    {
        var nomeArmazenado = _nomeSeguroService.CriarNomeSeguro(arquivo.FileName);
        var caminhoCompleto = CriarCaminhoCompleto(nomeArmazenado);

        // FileOptions.Asynchronous evita bloquear threads do servidor durante operacoes de disco.
        await using var fluxoDestino = new FileStream(
            caminhoCompleto,
            FileMode.CreateNew,
            FileAccess.Write,
            FileShare.None,
            bufferSize: 81920,
            options: FileOptions.Asynchronous);

        await arquivo.CopyToAsync(fluxoDestino, cancellationToken);

        var metadados = new Arquivo
        {
            Id = Guid.NewGuid(),
            NomeOriginal = arquivo.FileName,
            NomeArmazenado = nomeArmazenado,
            ContentType = string.IsNullOrWhiteSpace(arquivo.ContentType)
                ? "application/octet-stream"
                : arquivo.ContentType,
            TamanhoEmBytes = arquivo.Length,
            DataEnvioUtc = DateTime.UtcNow
        };

        _repositorioArquivos.Adicionar(metadados);

        return metadados;
    }

    public async Task<ArquivoDownload?> ObterParaDownloadAsync(Guid id, CancellationToken cancellationToken)
    {
        var metadados = _repositorioArquivos.BuscarPorId(id);

        if (metadados is null)
        {
            return null;
        }

        var caminhoCompleto = CriarCaminhoCompleto(metadados.NomeArmazenado);

        if (!File.Exists(caminhoCompleto))
        {
            return null;
        }

        var conteudo = await File.ReadAllBytesAsync(caminhoCompleto, cancellationToken);

        return new ArquivoDownload(metadados, conteudo);
    }

    public IReadOnlyCollection<Arquivo> ListarArquivos()
    {
        return _repositorioArquivos.Listar();
    }

    private string CriarCaminhoCompleto(string nomeArmazenado)
    {
        return Path.Combine(_pastaStorage, nomeArmazenado);
    }
}
