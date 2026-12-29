using Microsoft.AspNetCore.Mvc;
using YankeeHub.Models;
using YankeeHub.Services;

namespace YankeeHub.Controllers;

public class ClienteController : Controller
{
    private readonly ClienteService _clienteService;

    public ClienteController(ClienteService clienteService)
    {
        _clienteService = clienteService;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _clienteService.GetAllClientesAsync());
    }

    public IActionResult Create()
    {
        return View(new Cliente());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Cliente cliente)
    {
        if (!ModelState.IsValid)
        {
            return View(cliente);
        }

        await _clienteService.AddClienteAsync(cliente);
        TempData["Mensagem"] = "Cliente cadastrado.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var cliente = await _clienteService.GetClienteByIdAsync(id);
        return cliente == null ? NotFound() : View(cliente);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Cliente dados)
    {
        if (id != dados.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(dados);
        }

        var cliente = await _clienteService.GetClienteByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        cliente.Responsavel = dados.Responsavel;
        cliente.Empresa = dados.Empresa;
        cliente.CPF_CNPJ = dados.CPF_CNPJ;
        cliente.Telefone = dados.Telefone;
        cliente.Email = dados.Email;
        await _clienteService.UpdateClienteAsync(cliente);

        TempData["Mensagem"] = "Dados do cliente atualizados.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Details(int id, string situacao = "Todas", DateTime? de = null, DateTime? ate = null)
    {
        var cliente = await _clienteService.GetClienteByIdAsync(id);
        if (cliente == null)
        {
            return NotFound();
        }

        var ordens = cliente.OrdensDeServico.AsEnumerable();
        if (situacao == "Abertas")
        {
            ordens = ordens.Where(ordem => !ordem.Concluido);
        }
        else if (situacao == "Fechadas")
        {
            ordens = ordens.Where(ordem => ordem.Concluido);
        }

        if (de.HasValue)
        {
            ordens = ordens.Where(ordem => ordem.DataAbertura >= de.Value.Date);
        }

        if (ate.HasValue)
        {
            ordens = ordens.Where(ordem => ordem.DataAbertura < ate.Value.Date.AddDays(1));
        }

        return View(new ClienteDetalhesViewModel
        {
            Cliente = cliente,
            Ordens = ordens.OrderByDescending(ordem => ordem.DataAbertura).ToList(),
            Situacao = situacao,
            De = de,
            Ate = ate
        });
    }
}
