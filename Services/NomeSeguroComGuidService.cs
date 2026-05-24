using System.Text.RegularExpressions;

namespace SecureFileCloud.Services;

public sealed class NomeSeguroComGuidService : INomeSeguroService
{
    public string CriarNomeSeguro(string nomeOriginal)
    {
        var extensao = Path.GetExtension(nomeOriginal);

        if (string.IsNullOrWhiteSpace(extensao))
        {
            extensao = ".bin";
        }

        // Mantemos apenas a extensao para preservar o tipo do arquivo sem revelar o nome original.
        var extensaoLimpa = Regex.Replace(extensao.ToLowerInvariant(), "[^a-z0-9.]", string.Empty);

        return $"{Guid.NewGuid():N}{extensaoLimpa}";
    }
}
