using Microsoft.AspNetCore.Mvc;
using System.Text;
using System.Text.Json;
using TechNova.Core.Entities;

namespace TechNova.Web.Controllers;

public class ChamadosController : Controller
{
    private readonly HttpClient _httpClient;

    public ChamadosController()
    {
        _httpClient = new HttpClient();

        _httpClient.BaseAddress =
            new Uri("http://localhost:7001/");
    }

    public async Task<IActionResult> Index()
    {
        var response =
            await _httpClient.GetAsync("api/chamados");

        var json =
            await response.Content.ReadAsStringAsync();

        var chamados =
            JsonSerializer.Deserialize<List<Chamado>>(
                json,
                new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

        return View(chamados);
    }

    [HttpPost]
    public async Task<IActionResult> Criar(Chamado chamado)
    {
        var json =
            JsonSerializer.Serialize(chamado);

        var content =
            new StringContent(
                json,
                Encoding.UTF8,
                "application/json");

        await _httpClient.PostAsync(
            "api/chamados",
            content);

        return RedirectToAction(nameof(Index));
    }
}