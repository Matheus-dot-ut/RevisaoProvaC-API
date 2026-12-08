using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoService
{
    Jogo Inserir(Jogo jogo);
    bool Atualizar(int id, Jogo jogo);
    bool Remover(int id);
    IEnumerable<Jogo> ListarTodos();
    Jogo? BuscarPorId(int id);
    IEnumerable<Jogo> ListarPorGenero(string genero);
    IEnumerable<Jogo> ListarAtivos();
    IEnumerable<Jogo> ListarPorFaixaDePreco(decimal minimo, decimal maximo);
}
