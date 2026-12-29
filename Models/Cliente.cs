using System.ComponentModel.DataAnnotations;

namespace YankeeHub.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string? Responsavel { get; set; }

        [StringLength(100)]
        public string? Empresa { get; set; }

        [StringLength(20)]
        public string? CPF_CNPJ { get; set; }

        [StringLength(15)]
        public string? Telefone { get; set; }

        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100)]
        public string? Email { get; set; }

        public ICollection<OrdemDeServico> OrdensDeServico { get; set; } = new List<OrdemDeServico>();
    }
}
