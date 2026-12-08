using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService(IJogoRepository repository) : IJogoService
{
    public Jogo Inserir(Jogo jogo)
    {
        Validar(jogo);
        return repository.Inserir(jogo);
    }

    public bool Atualizar(int id, Jogo jogo)
    {
        if (repository.BuscarPorId(id) is null)
            return false;

        jogo.Id = id;
        Validar(jogo, id);
        return repository.Atualizar(jogo);
    }

    public bool Remover(int id)
    {
        return repository.Remover(id);
    }

    public IEnumerable<Jogo> ListarTodos()
    {
        return repository.ListarTodos();
    }

    public Jogo? BuscarPorId(int id)
    {
        return repository.BuscarPorId(id);
    }

    public IEnumerable<Jogo> ListarPorGenero(string genero)
    {
        return repository.ListarPorGenero(genero.Trim());
    }

    public IEnumerable<Jogo> ListarAtivos()
    {
        return repository.ListarAtivos();
    }

    public IEnumerable<Jogo> ListarPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        if (minimo < 0 || maximo < minimo)
            throw new ArgumentException("Faixa de preco invalida.");

        return repository.ListarPorFaixaDePreco(minimo, maximo);
    }

    private void Validar(Jogo jogo, int? ignorarId = null)
    {
        if (string.IsNullOrWhiteSpace(jogo.Titulo))
            throw new ArgumentException("O titulo e obrigatorio.");

        jogo.Titulo = jogo.Titulo.Trim();

        if (repository.ExisteTitulo(jogo.Titulo, ignorarId))
            throw new InvalidOperationException("Ja existe um jogo com esse titulo.");
    }
}
