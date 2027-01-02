using Microsoft.EntityFrameworkCore;
using YankeeHub.Models;

namespace YankeeHub.Data;

public class YankeeHubContext : DbContext
{
    public YankeeHubContext(DbContextOptions<YankeeHubContext> options) : base(options)
    {
    }

    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<OrdemDeServico> OrdensDeServico => Set<OrdemDeServico>();
    public DbSet<ItemDeServico> ItensDeServico => Set<ItemDeServico>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Cliente>().ToTable("Clientes");
        modelBuilder.Entity<OrdemDeServico>().ToTable("OrdensDeServico");
        modelBuilder.Entity<ItemDeServico>().ToTable("ItensDeServico");

        modelBuilder.Entity<Cliente>().Property(cliente => cliente.Empresa).IsRequired(false);
        modelBuilder.Entity<Cliente>().Property(cliente => cliente.Telefone).IsRequired(false);
        modelBuilder.Entity<Cliente>().Property(cliente => cliente.Email).IsRequired(false);

        modelBuilder.Entity<Cliente>()
            .HasMany(cliente => cliente.OrdensDeServico)
            .WithOne(ordem => ordem.Cliente)
            .HasForeignKey(ordem => ordem.ClienteId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<OrdemDeServico>()
            .HasMany(ordem => ordem.Itens)
            .WithOne(item => item.OrdemDeServico)
            .HasForeignKey(item => item.OrdemDeServicoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ItemDeServico>()
            .Property(item => item.Valor)
            .HasColumnType("decimal(10, 2)");
    }
}
