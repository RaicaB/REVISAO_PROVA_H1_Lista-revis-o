using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Uniaraxa.Domain.Entities;

namespace Uniaraxa.Domain.Interfaces;

public interface IJogoRepository
{
    IEnumerable<Jogo> Listar();
    Jogo? BuscarPorId(int id);
    Jogo? BuscarPorTitulo(string titulo);
    IEnumerable<Jogo> BuscarPorGenero(string genero);
    IEnumerable<Jogo> ListarAtivos();
    int Inserir(Jogo jogo);
    bool Alterar(Jogo jogo);
    bool Remover(int id);
}