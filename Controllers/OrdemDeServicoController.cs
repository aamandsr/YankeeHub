using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using YankeeHub.Models;
using YankeeHub.Services;

namespace YankeeHub.Controllers;

public class OrdemDeServicoController : Controller
{
    private readonly OrdemDeServicoService _ordemService;
    private readonly ClienteService _clienteService;

    public OrdemDeServicoController(OrdemDeServicoService ordemService, ClienteService clienteService)
    {
        _ordemService = ordemService;
        _clienteService = clienteService;
    }

    public async Task<IActionResult> Index(DateTime? de, DateTime? ate)
    {
        ViewData["De"] = de?.ToString("yyyy-MM-dd");
        ViewData["Ate"] = ate?.ToString("yyyy-MM-dd");
        return View("Pending", await _ordemService.GetPendentesAsync(de, ate));
    }

    public async Task<IActionResult> Create(int? clienteId)
    {
        return View(await PrepararCriacaoAsync(new CriarOrdemViewModel { ClienteId = clienteId ?? 0 }));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CriarOrdemViewModel model)
    {
        if (ModelState.IsValid && await _clienteService.GetClienteByIdAsync(model.ClienteId) != null)
        {
            var ordem = await _ordemService.CreateAsync(model.ClienteId);
            TempData["Mensagem"] = "Ordem de serviço criada.";
            return RedirectToAction(nameof(Details), new { id = ordem.Id });
        }

        if (ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(model.ClienteId), "O cliente selecionado não foi encontrado.");
        }

        return View(await PrepararCriacaoAsync(model));
    }

    public async Task<IActionResult> Details(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        return ordem == null ? NotFound() : View(ordem);
    }

    public async Task<IActionResult> Edit(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Concluido)
        {
            return BadRequest("Ordens encerradas não podem ser editadas.");
        }

        var model = new EditarOrdemViewModel
        {
            Id = ordem.Id,
            Codigo = ordem.Codigo,
            ClienteId = ordem.ClienteId
        };
        return View(await PrepararEdicaoAsync(model));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditarOrdemViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Concluido)
        {
            return BadRequest("Ordens encerradas não podem ser editadas.");
        }

        if (ModelState.IsValid && await _clienteService.GetClienteByIdAsync(model.ClienteId) != null)
        {
            await _ordemService.UpdateClienteAsync(ordem, model.ClienteId);
            TempData["Mensagem"] = "Ordem de serviço atualizada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (ModelState.IsValid)
        {
            ModelState.AddModelError(nameof(model.ClienteId), "O cliente selecionado não foi encontrado.");
        }

        return View(await PrepararEdicaoAsync(model));
    }

    public async Task<IActionResult> AddItem(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Concluido)
        {
            return BadRequest("Não é possível adicionar itens a uma ordem encerrada.");
        }

        ViewBag.Ordem = ordem;
        return View(new AdicionarItemViewModel { OrdemDeServicoId = id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> AddItem(int id, AdicionarItemViewModel model)
    {
        if (id != model.OrdemDeServicoId)
        {
            return BadRequest();
        }

        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Concluido)
        {
            return BadRequest("Não é possível adicionar itens a uma ordem encerrada.");
        }

        if (!ModelState.IsValid)
        {
            ViewBag.Ordem = ordem;
            return View(model);
        }

        await _ordemService.AddItemAsync(new ItemDeServico
        {
            OrdemDeServicoId = model.OrdemDeServicoId,
            Titulo = model.Titulo,
            Descricao = model.Descricao,
            Valor = model.Valor
        });

        TempData["Mensagem"] = "Item/serviço adicionado.";
        return RedirectToAction(nameof(Details), new { id = model.OrdemDeServicoId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Close(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Concluido)
        {
            TempData["Mensagem"] = "Esta OS já estava encerrada.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!await _ordemService.EncerrarAsync(id))
        {
            return Conflict("A OS foi alterada por outra solicitação. Atualize a página e tente novamente.");
        }

        TempData["Mensagem"] = "Ordem encerrada.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Reopen(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Pago)
        {
            return BadRequest("Uma OS paga não pode ser reaberta.");
        }

        if (!ordem.Concluido)
        {
            TempData["Mensagem"] = "Esta OS já estava aberta.";
            return RedirectToAction(nameof(Details), new { id });
        }

        if (!await _ordemService.ReabrirAsync(id))
        {
            return Conflict("A OS foi alterada por outra solicitação. Atualize a página e tente novamente.");
        }

        TempData["Mensagem"] = "OS reaberta. A data de fechamento foi removida.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Pending(DateTime? de, DateTime? ate)
    {
        ViewData["De"] = de?.ToString("yyyy-MM-dd");
        ViewData["Ate"] = ate?.ToString("yyyy-MM-dd");
        return View(await _ordemService.GetPendentesAsync(de, ate));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkPaid(int id)
    {
        var ordem = await _ordemService.GetByIdAsync(id);
        if (ordem == null)
        {
            return NotFound();
        }

        if (ordem.Pago)
        {
            TempData["Mensagem"] = "Esta OS já estava marcada como paga.";
            return RedirectToAction(nameof(Pending));
        }

        if (!await _ordemService.MarcarComoPagaAsync(id))
        {
            return Conflict("A OS foi alterada por outra solicitação. Atualize a página e tente novamente.");
        }

        TempData["Mensagem"] = "Pagamento registrado.";
        return RedirectToAction(nameof(Pending));
    }

    private async Task<CriarOrdemViewModel> PrepararCriacaoAsync(CriarOrdemViewModel model)
    {
        model.Clientes = await ObterOpcoesDeClienteAsync();
        return model;
    }

    private async Task<EditarOrdemViewModel> PrepararEdicaoAsync(EditarOrdemViewModel model)
    {
        model.Clientes = await ObterOpcoesDeClienteAsync();
        return model;
    }

    private async Task<List<SelectListItem>> ObterOpcoesDeClienteAsync()
    {
        var clientes = await _clienteService.GetAllClientesAsync();
        return clientes.Select(cliente => new SelectListItem
        {
            Value = cliente.Id.ToString(),
            Text = string.IsNullOrWhiteSpace(cliente.Responsavel)
                ? cliente.Empresa ?? "Empresa não informada"
                : string.IsNullOrWhiteSpace(cliente.Empresa)
                    ? cliente.Responsavel
                    : $"{cliente.Empresa} - {cliente.Responsavel}"
        }).ToList();
    }
}
