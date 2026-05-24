using Microsoft.AspNetCore.Mvc;
using SecureFileCloud.DTOs;
using SecureFileCloud.Filtros;
using SecureFileCloud.Services;

namespace SecureFileCloud.Controllers;

[ApiController]
[Route("arquivo")]
public sealed class ArquivoController : ControllerBase
{
    private readonly IArmazenamentoArquivoService _armazenamentoArquivoService;
    private readonly ILogger<ArquivoController> _logger;

    public ArquivoController(
        IArmazenamentoArquivoService armazenamentoArquivoService,
        ILogger<ArquivoController> logger)
    {
        _armazenamentoArquivoService = armazenamentoArquivoService;
        _logger = logger;
    }

    [HttpPost("enviar")]
    [ValidadorDeChave]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ArquivoUploadResposta>> Enviar(
        [FromForm] ArquivoUploadRequisicao requisicao,
        CancellationToken cancellationToken)
    {
        var arquivo = requisicao.Arquivo;

        if (arquivo is null || arquivo.Length == 0)
        {
            return BadRequest(new { mensagem = "Envie um arquivo valido no campo 'arquivo'." });
        }

        _logger.LogInformation(
            "Upload iniciado. Nome original: {NomeOriginal}. Tamanho: {Tamanho} bytes.",
            arquivo.FileName,
            arquivo.Length);

        var arquivoSalvo = await _armazenamentoArquivoService.SalvarAsync(arquivo, cancellationToken);
        var rotaDownload = Url.Action(action: nameof(Baixar), values: new { id = arquivoSalvo.Id })
            ?? $"/arquivo/baixar/{arquivoSalvo.Id}";

        return Created(rotaDownload, ArquivoUploadResposta.Criar(arquivoSalvo, rotaDownload));
    }

    [HttpGet("baixar/{id:guid}")]
    [ValidadorDeChave]
    public async Task<IActionResult> Baixar(Guid id, CancellationToken cancellationToken)
    {
        var arquivoDownload = await _armazenamentoArquivoService.ObterParaDownloadAsync(id, cancellationToken);

        if (arquivoDownload is null)
        {
            _logger.LogError("Falha no download. Arquivo com id {ArquivoId} nao foi encontrado.", id);
            return NotFound(new { mensagem = "Arquivo nao encontrado." });
        }

        return File(
            arquivoDownload.Conteudo,
            arquivoDownload.DadosArquivo.ContentType,
            arquivoDownload.DadosArquivo.NomeOriginal);
    }

    [HttpGet]
    [ValidadorDeChave]
    public ActionResult<IReadOnlyCollection<ArquivoResumoResposta>> Listar()
    {
        var arquivos = _armazenamentoArquivoService
            .ListarArquivos()
            .Select(ArquivoResumoResposta.Criar)
            .ToList();

        return Ok(arquivos);
    }
}
