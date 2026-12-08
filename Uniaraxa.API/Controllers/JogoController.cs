using Microsoft.AspNetCore.Mvc;
using Uniaraxa.Domain.Entities;
using Uniaraxa.Domain.Interfaces;

namespace Uniaraxa.API.Controllers;

[ApiController]
[Route("api/jogos")]
public class JogoController(IJogoService service) : ControllerBase
{
    [HttpGet]
    public IActionResult ListarTodos()
    {
        return Ok(service.ListarTodos());
    }

    [HttpGet("{id:int}")]
    public IActionResult BuscarPorId(int id)
    {
        var jogo = service.BuscarPorId(id);
        if (jogo is null)
            return NotFound();

        return Ok(jogo);
    }

    [HttpGet("genero/{genero}")]
    public IActionResult ListarPorGenero(string genero)
    {
        return Ok(service.ListarPorGenero(genero));
    }

    [HttpGet("ativos")]
    public IActionResult ListarAtivos()
    {
        return Ok(service.ListarAtivos());
    }

    [HttpGet("preco")]
    public IActionResult ListarPorFaixaDePreco([FromQuery] decimal minimo, [FromQuery] decimal maximo)
    {
        try
        {
            return Ok(service.ListarPorFaixaDePreco(minimo, maximo));
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
    }

    [HttpPost]
    public IActionResult Inserir([FromBody] Jogo jogo)
    {
        try
        {
            var criado = service.Inserir(jogo);
            return CreatedAtAction(nameof(BuscarPorId), new { id = criado.Id }, criado);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public IActionResult Atualizar(int id, [FromBody] Jogo jogo)
    {
        try
        {
            bool atualizado = service.Atualizar(id, jogo);
            if (!atualizado)
                return NotFound();

            return NoContent();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensagem = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { mensagem = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public IActionResult Remover(int id)
    {
        bool removido = service.Remover(id);
        if (!removido)
            return NotFound();

        return NoContent();
    }
}
