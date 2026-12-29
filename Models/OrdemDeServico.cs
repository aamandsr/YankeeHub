using System.ComponentModel.DataAnnotations;

namespace YankeeHub.Models
{
    public class OrdemDeServico
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Selecione um cliente.")]
        public int ClienteId { get; set; }

        [Required]
        [StringLength(50)]
        public string Codigo { get; set; } = string.Empty;

        public DateTime DataAbertura { get; set; }
        public DateTime? DataFechamento { get; set; }
        public bool Pago { get; set; }
        public bool Concluido { get; set; }

        public Cliente? Cliente { get; set; }
        public ICollection<ItemDeServico> Itens { get; set; } = new List<ItemDeServico>();
    }
}
