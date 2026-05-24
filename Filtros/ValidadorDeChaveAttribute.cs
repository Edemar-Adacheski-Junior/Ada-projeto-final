using Microsoft.AspNetCore.Mvc;

namespace SecureFileCloud.Filtros;

public sealed class ValidadorDeChaveAttribute : TypeFilterAttribute
{
    public ValidadorDeChaveAttribute()
        : base(typeof(ValidadorDeChaveFilter))
    {
    }
}
