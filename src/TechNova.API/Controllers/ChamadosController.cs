using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TechNova.API.Data;
using TechNova.Core.Entities;

namespace TechNova.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChamadosController : ControllerBase
{
    private readonly AppDbContext _context;

    public ChamadosController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var chamados =
            await _context.Chamados.ToListAsync();

        return Ok(chamados);
    }

    [HttpPost]
    public async Task<IActionResult> Post(
        Chamado chamado)
    {
        _context.Chamados.Add(chamado);

        await _context.SaveChangesAsync();

        return Ok(chamado);
    }
}