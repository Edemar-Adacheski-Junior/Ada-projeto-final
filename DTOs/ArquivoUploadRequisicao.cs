using Microsoft.AspNetCore.Mvc;

namespace SecureFileCloud.DTOs;

public sealed class ArquivoUploadRequisicao
{
    [FromForm(Name = "arquivo")]
    public IFormFile? Arquivo { get; init; }
}
