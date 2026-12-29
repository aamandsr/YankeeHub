using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace YankeeHub.Models;

public class EditarOrdemViewModel
{
    public int Id { get; set; }
    public string Codigo { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
    public int ClienteId { get; set; }

    public IEnumerable<SelectListItem> Clientes { get; set; } = Array.Empty<SelectListItem>();
}
