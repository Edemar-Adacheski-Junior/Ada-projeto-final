using SecureFileCloud.Models;

namespace SecureFileCloud.Repositorios;

public interface IRepositorioArquivos
{
    void Adicionar(Arquivo arquivo);

    Arquivo? BuscarPorId(Guid id);

    IReadOnlyCollection<Arquivo> Listar();
}
