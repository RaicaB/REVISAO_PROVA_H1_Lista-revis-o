using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Exceptions;
using Uniaraxa.Domain.Interfaces;
using Uniaraxa.Service.Interfaces;

namespace Uniaraxa.Service.Services;

public class JogoService(IJogoRepository repositorio) : IJogoService
{
    public IEnumerable<Jogo> Listar() => repositorio.Listar();

    public Jogo? BuscarPorId(int id) => repositorio.BuscarPorId(id);

    public IEnumerable<Jogo> BuscarPorGenero(string genero) => repositorio.BuscarPorGenero(genero);

    public IEnumerable<Jogo> ListarAtivos() => repositorio.ListarAtivos();

    public Jogo Cadastrar(Jogo jogo)
    {
        jogo.Titulo = jogo.Titulo.Trim();

        // RN01: não permitir título duplicado resumo de estudos RMB
        if (repositorio.BuscarPorTitulo(jogo.Titulo) is not null)
            throw new RegraNegocioException($"Já existe um jogo com o título '{jogo.Titulo}'.");

        jogo.Id = repositorio.Inserir(jogo);
        return jogo;
    }

    public bool Atualizar(int id, Jogo jogo)
    {
        if (repositorio.BuscarPorId(id) is null)
            return false;

        jogo.Id = id;
        jogo.Titulo = jogo.Titulo.Trim();

        // RN01: na atualização, ignora o próprio registro p resumoo de estudos RMb
        var mesmoTitulo = repositorio.BuscarPorTitulo(jogo.Titulo);
        if (mesmoTitulo is not null && mesmoTitulo.Id != id)
            throw new RegraNegocioException($"Já existe outro jogo com o título '{jogo.Titulo}'.");

        return repositorio.Alterar(jogo);
    }

    public bool Excluir(int id) => repositorio.Remover(id);
}