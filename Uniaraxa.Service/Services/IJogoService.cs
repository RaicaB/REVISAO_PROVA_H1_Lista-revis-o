using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Service.Interfaces;

public interface IJogoService
{
    IEnumerable<Jogo> Listar();
    Jogo? BuscarPorId(int id);
    IEnumerable<Jogo> BuscarPorGenero(string genero);
    IEnumerable<Jogo> ListarAtivos();
    Jogo Cadastrar(Jogo jogo);
    bool Atualizar(int id, Jogo jogo);
    bool Excluir(int id);
}