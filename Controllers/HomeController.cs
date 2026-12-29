using Microsoft.AspNetCore.Mvc;
using YankeeHub.Services;

namespace YankeeHub.Controllers;

public class HomeController : Controller
{
    private readonly OrdemDeServicoService _ordemService;

    public HomeController(OrdemDeServicoService ordemService)
    {
        _ordemService = ordemService;
    }

    public async Task<IActionResult> Index(DateTime? de, DateTime? ate)
    {
        ViewData["De"] = de?.ToString("yyyy-MM-dd");
        ViewData["Ate"] = ate?.ToString("yyyy-MM-dd");
        return View(await _ordemService.GetAbertasAsync(de, ate));
    }

    public IActionResult Error()
    {
        return View();
    }
}
