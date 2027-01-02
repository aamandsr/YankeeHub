using System.ComponentModel.DataAnnotations;

namespace YankeeHub.Models
{
    public class Cliente
    {
        public int Id { get; set; }

        [StringLength(100)]
        public string? Responsavel { get; set; }

        [Required(ErrorMessage = "Informe a empresa.")]
        [StringLength(100)]
        public string? Empresa { get; set; }

        [StringLength(20)]
        public string? CPF_CNPJ { get; set; }

        [Required(ErrorMessage = "Informe o telefone.")]
        [StringLength(15)]
        public string? Telefone { get; set; }

        [Required(ErrorMessage = "Informe o e-mail.")]
        [EmailAddress(ErrorMessage = "Informe um e-mail válido.")]
        [StringLength(100)]
        public string? Email { get; set; }

        public ICollection<OrdemDeServico> OrdensDeServico { get; set; } = new List<OrdemDeServico>();
    }
}
