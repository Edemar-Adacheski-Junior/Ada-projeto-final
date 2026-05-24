using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Options;
using SecureFileCloud.Configuracoes;

namespace SecureFileCloud.Filtros;

public sealed class ValidadorDeChaveFilter : IAsyncActionFilter
{
    private readonly SegurancaOptions _segurancaOptions;
    private readonly ILogger<ValidadorDeChaveFilter> _logger;

    public ValidadorDeChaveFilter(
        IOptions<SegurancaOptions> segurancaOptions,
        ILogger<ValidadorDeChaveFilter> logger)
    {
        _segurancaOptions = segurancaOptions.Value;
        _logger = logger;
    }

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var cabecalhos = context.HttpContext.Request.Headers;

        if (!cabecalhos.TryGetValue(_segurancaOptions.NomeCabecalhoToken, out var tokenRecebido) ||
            NormalizarToken(tokenRecebido.ToString()) != _segurancaOptions.TokenDeAcesso)
        {
            _logger.LogWarning("Tentativa de acesso bloqueada por token ausente ou invalido.");

            context.Result = new UnauthorizedObjectResult(new
            {
                mensagem = $"Informe um token valido no header '{_segurancaOptions.NomeCabecalhoToken}'."
            });

            return;
        }

        await next();
    }

    private static string NormalizarToken(string tokenRecebido)
    {
        var token = tokenRecebido.Trim();

        // Ajuda em testes manuais caso alguem cole "Bearer token" no Swagger.
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            token = token["Bearer ".Length..].Trim();
        }

        return token;
    }
}
