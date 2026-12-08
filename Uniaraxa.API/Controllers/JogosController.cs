using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Exceptions;
using Uniaraxa.Service.Interfaces;

namespace Uniaraxa.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class JogosController(IJogoService servico) : ControllerBase
{
    [HttpGet]
    public IActionResult Get() => Ok(servico.Listar());

    [HttpGet("ativos")]
    public IActionResult GetAtivos() => Ok(servico.ListarAtivos());

    [HttpGet("genero/{genero}")]
    public IActionResult GetPorGenero(string genero) => Ok(servico.BuscarPorGenero(genero));

    [HttpGet("{id:int}")]
    public IActionResult GetPorId(int id)
    {
        var jogo = servico.BuscarPorId(id);
        return jogo is null ? NotFound() : Ok(jogo);
    }

    [HttpPost]
    public IActionResult Post(Jogo jogo)
    {
        try
        {
            var criado = servico.Cadastrar(jogo);
            return CreatedAtAction(nameof(GetPorId), new { id = criado.Id }, criado);
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, Jogo jogo)
    {
        try
        {
            return servico.Atualizar(id, jogo) ? NoContent() : NotFound();
        }
        catch (RegraNegocioException ex)
        {
            return Conflict(new { erro = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
        => servico.Excluir(id) ? NoContent() : NotFound();
}