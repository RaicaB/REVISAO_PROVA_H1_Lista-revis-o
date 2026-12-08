using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Infra.Context;

namespace Uniaraxa.Infra.Repositories;

public class JogoRepository(DbContext contexto) : IJogoRepository
{
    private const string Colunas =
        "Id, Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo";

    public IEnumerable<Jogo> Listar()
    {
        using var conexao = contexto.CreateConnection();
        return conexao.Query<Jogo>($"SELECT {Colunas} FROM Jogo ORDER BY Titulo");
    }

    public Jogo? BuscarPorId(int id)
    {
        using var conexao = contexto.CreateConnection();
        return conexao.QuerySingleOrDefault<Jogo>(
            $"SELECT {Colunas} FROM Jogo WHERE Id = @id",
            new { id });
    }

    public Jogo? BuscarPorTitulo(string titulo)
    {
        using var conexao = contexto.CreateConnection();
        return conexao.QueryFirstOrDefault<Jogo>(
            $"SELECT {Colunas} FROM Jogo WHERE Titulo = @titulo COLLATE NOCASE",
            new { titulo });
    }

    public IEnumerable<Jogo> BuscarPorGenero(string genero)
    {
        using var conexao = contexto.CreateConnection();
        return conexao.Query<Jogo>(
            $"SELECT {Colunas} FROM Jogo WHERE Genero = @genero COLLATE NOCASE ORDER BY Titulo",
            new { genero });
    }

    public IEnumerable<Jogo> ListarAtivos()
    {
        using var conexao = contexto.CreateConnection();
        return conexao.Query<Jogo>(
            $"SELECT {Colunas} FROM Jogo WHERE Ativo = 1 ORDER BY Titulo");
    }

    public int Inserir(Jogo jogo)
    {
        using var conexao = contexto.CreateConnection();
        return conexao.ExecuteScalar<int>("""
            INSERT INTO Jogo (Titulo, Genero, AnoLancamento, Desenvolvedora, Preco, Ativo)
            VALUES (@Titulo, @Genero, @AnoLancamento, @Desenvolvedora, @Preco, @Ativo);
            SELECT last_insert_rowid();
            """, jogo);
    }

    public bool Alterar(Jogo jogo)
    {
        using var conexao = contexto.CreateConnection();
        var linhas = conexao.Execute("""
            UPDATE Jogo
               SET Titulo = @Titulo,
                   Genero = @Genero,
                   AnoLancamento = @AnoLancamento,
                   Desenvolvedora = @Desenvolvedora,
                   Preco = @Preco,
                   Ativo = @Ativo
             WHERE Id = @Id
            """, jogo);
        return linhas > 0;
    }

    public bool Remover(int id)
    {
        using var conexao = contexto.CreateConnection();
        return conexao.Execute("DELETE FROM Jogo WHERE Id = @id", new { id }) > 0;
    }
}