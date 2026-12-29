using System.ComponentModel.DataAnnotations;

namespace YankeeHub.Models;

public class AdicionarItemViewModel
{
    public int OrdemDeServicoId { get; set; }

    [Required(ErrorMessage = "Informe o título.")]
    [StringLength(100)]
    public string Titulo { get; set; } = string.Empty;

    public string? Descricao { get; set; }

    [Range(typeof(decimal), "0", "99999999.99", ErrorMessage = "O valor deve ser zero ou maior.")]
    public decimal Valor { get; set; }
}
