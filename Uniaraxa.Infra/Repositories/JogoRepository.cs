using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository(DbContext context) : IJogoRepository
{
    private const string SelectBase =
        "SELECT Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo FROM Jogo";

    public Jogo Inserir(Jogo jogo)
    {
        using var conn = context.CreateConnection();
        const string sql = @"
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();";

        jogo.Id = conn.ExecuteScalar<int>(sql, jogo);
        return jogo;
    }

    public bool Atualizar(Jogo jogo)
    {
        using var conn = context.CreateConnection();
        const string sql = @"
            UPDATE Jogo
            SET Titulo = @Titulo,
                Genero = @Genero,
                AnoLancamento = @AnoLancamento,
                Desenvolvedora = @Desenvolvedora,
                Preco = @Preco,
                Ativo = @Ativo
            WHERE Id = @Id;";

        return conn.Execute(sql, jogo) > 0;
    }

    public bool Remover(int id)
    {
        using var conn = context.CreateConnection();
        const string sql = "DELETE FROM Jogo WHERE Id = @id;";
        return conn.Execute(sql, new { id }) > 0;
    }

    public IEnumerable<Jogo> ListarTodos()
    {
        using var conn = context.CreateConnection();
        return conn.Query<Jogo>(SelectBase);
    }

    public Jogo? BuscarPorId(int id)
    {
        using var conn = context.CreateConnection();
        const string sql = $"{SelectBase} WHERE Id = @id;";
        return conn.QueryFirstOrDefault<Jogo>(sql, new { id });
    }

    public IEnumerable<Jogo> ListarPorGenero(string genero)
    {
        using var conn = context.CreateConnection();
        const string sql = $"{SelectBase} WHERE Genero = @genero COLLATE NOCASE;";
        return conn.Query<Jogo>(sql, new { genero });
    }

    public IEnumerable<Jogo> ListarAtivos()
    {
        using var conn = context.CreateConnection();
        const string sql = $"{SelectBase} WHERE Ativo = 1;";
        return conn.Query<Jogo>(sql);
    }

    public IEnumerable<Jogo> ListarPorFaixaDePreco(decimal minimo, decimal maximo)
    {
        using var conn = context.CreateConnection();
        const string sql = $"{SelectBase} WHERE Preco BETWEEN @minimo AND @maximo ORDER BY Preco;";
        return conn.Query<Jogo>(sql, new { minimo, maximo });
    }

    public bool ExisteTitulo(string titulo, int? ignorarId = null)
    {
        using var conn = context.CreateConnection();
        const string sql = @"
            SELECT COUNT(1)
            FROM Jogo
            WHERE Titulo = @titulo COLLATE NOCASE
              AND (@ignorarId IS NULL OR Id <> @ignorarId);";

        return conn.ExecuteScalar<int>(sql, new { titulo, ignorarId }) > 0;
    }
}
