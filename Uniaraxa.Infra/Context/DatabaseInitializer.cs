//using Dapper;

//namespace Uniaraxa.Infra.Context;

//public sealed class DatabaseInitializer(DbContext context)
//{
   // public void Initialize()
    //{
       // using var connection = context.CreateConnection();
        //connection.Open();

        // EXEMPLO: adapte o SQL às tabelas do enunciado.
        /*
        connection.Execute(@"
            CREATE TABLE IF NOT EXISTS Produto (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Nome TEXT NOT NULL,
                Preco REAL NOT NULL,
                Estoque INTEGER NOT NULL
            );
        ");
        */

        // TODO: escreva aqui os comandos CREATE TABLE da atividade.
using Dapper;

namespace Uniaraxa.Infra.Context;

public sealed class DatabaseInitializer(DbContext context)
{
    public void Initialize()
    {
        using var connection = context.CreateConnection();
        connection.Open();

        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Jogo
            (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Titulo TEXT NOT NULL,
                Genero TEXT NOT NULL,
                AnoLancamento INTEGER NOT NULL,
                Desenvolvedora TEXT NOT NULL,
                Preco REAL NOT NULL,
                Ativo INTEGER NOT NULL DEFAULT 1
            );
            """);
    }
}