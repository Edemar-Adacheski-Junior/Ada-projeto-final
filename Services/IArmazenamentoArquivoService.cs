using Microsoft.AspNetCore.Http;
using SecureFileCloud.Models;

namespace SecureFileCloud.Services;

public interface IArmazenamentoArquivoService
{
    Task<Arquivo> SalvarAsync(IFormFile arquivo, CancellationToken cancellationToken);

    Task<ArquivoDownload?> ObterParaDownloadAsync(Guid id, CancellationToken cancellationToken);

    IReadOnlyCollection<Arquivo> ListarArquivos();
}
