using System.Diagnostics;
using Microsoft.Extensions.Options;
using SecureFileCloud.Configuracoes;

namespace SecureFileCloud.Middlewares;

public sealed class AuditoriaDeTrafegoMiddleware
{
    private readonly RequestDelegate _proximo;
    private readonly ILogger<AuditoriaDeTrafegoMiddleware> _logger;
    private readonly long _limiteBytes;

    public AuditoriaDeTrafegoMiddleware(
        RequestDelegate proximo,
        ILogger<AuditoriaDeTrafegoMiddleware> logger,
        IOptions<ArmazenamentoOptions> armazenamentoOptions)
    {
        _proximo = proximo;
        _logger = logger;
        _limiteBytes = armazenamentoOptions.Value.TamanhoMaximoBytes;
    }

    public async Task InvokeAsync(HttpContext contexto)
    {
        if (contexto.Request.ContentLength is > 0 &&
            contexto.Request.ContentLength > _limiteBytes)
        {
            _logger.LogWarning(
                "Requisicao bloqueada. Metodo: {Metodo}. Tamanho: {Tamanho} bytes. Limite: {Limite} bytes.",
                contexto.Request.Method,
                contexto.Request.ContentLength,
                _limiteBytes);

            contexto.Response.StatusCode = StatusCodes.Status413PayloadTooLarge;
            await contexto.Response.WriteAsync("Arquivo maior que o limite permitido de 5 MB.");
            return;
        }

        var cronometro = Stopwatch.StartNew();

        try
        {
            await _proximo(contexto);
        }
        finally
        {
            cronometro.Stop();

            _logger.LogInformation(
                "HTTP {Metodo} {Caminho} respondeu {StatusCode} em {TempoMs} ms.",
                contexto.Request.Method,
                contexto.Request.Path,
                contexto.Response.StatusCode,
                cronometro.ElapsedMilliseconds);
        }
    }
}
