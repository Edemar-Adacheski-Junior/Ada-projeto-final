using SecureFileCloud.Models;

namespace SecureFileCloud.Repositorios;

public sealed class RepositorioArquivosEmMemoria : IRepositorioArquivos
{
    private readonly object _controleConcorrencia = new();
    private readonly Dictionary<string, Arquivo> _arquivos = new(StringComparer.OrdinalIgnoreCase);

    public void Adicionar(Arquivo arquivo)
    {
        lock (_controleConcorrencia)
        {
            _arquivos[arquivo.Id.ToString()] = arquivo;
        }
    }

    public Arquivo? BuscarPorId(Guid id)
    {
        lock (_controleConcorrencia)
        {
            return _arquivos.GetValueOrDefault(id.ToString());
        }
    }

    public IReadOnlyCollection<Arquivo> Listar()
    {
        lock (_controleConcorrencia)
        {
            // LINQ deixa a consulta declarativa e facilita explicar a ordenacao na apresentacao.
            return _arquivos.Values
                .OrderByDescending(arquivo => arquivo.DataEnvioUtc)
                .ToList();
        }
    }
}
