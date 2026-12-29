namespace YankeeHub.Models;

public class ClienteDetalhesViewModel
{
    public Cliente Cliente { get; set; } = new();
    public IReadOnlyList<OrdemDeServico> Ordens { get; set; } = Array.Empty<OrdemDeServico>();
    public string Situacao { get; set; } = "Todas";
    public DateTime? De { get; set; }
    public DateTime? Ate { get; set; }
}
