using Microsoft.EntityFrameworkCore;
using YankeeHub.Data;
using YankeeHub.Models;

namespace YankeeHub.Services;

public class OrdemDeServicoService
{
    private readonly YankeeHubContext _context;

    public OrdemDeServicoService(YankeeHubContext context)
    {
        _context = context;
    }

    public Task<List<OrdemDeServico>> GetAbertasAsync(DateTime? de, DateTime? ate)
    {
        var query = _context.OrdensDeServico
            .AsNoTracking()
            .Include(ordem => ordem.Cliente)
            .Where(ordem => !ordem.Concluido);

        if (de.HasValue)
        {
            query = query.Where(ordem => ordem.DataAbertura >= de.Value.Date);
        }

        if (ate.HasValue)
        {
            query = query.Where(ordem => ordem.DataAbertura < ate.Value.Date.AddDays(1));
        }

        return query.OrderByDescending(ordem => ordem.DataAbertura).ToListAsync();
    }

    public Task<List<OrdemDeServico>> GetPendentesAsync(DateTime? de, DateTime? ate)
    {
        var query = _context.OrdensDeServico
            .AsNoTracking()
            .Include(ordem => ordem.Cliente)
            .Where(ordem => ordem.Concluido && !ordem.Pago);

        if (de.HasValue)
        {
            query = query.Where(ordem => ordem.DataFechamento >= de.Value.Date);
        }

        if (ate.HasValue)
        {
            query = query.Where(ordem => ordem.DataFechamento < ate.Value.Date.AddDays(1));
        }

        return query.OrderByDescending(ordem => ordem.DataFechamento).ToListAsync();
    }

    public Task<OrdemDeServico?> GetByIdAsync(int id)
    {
        return _context.OrdensDeServico
            .Include(ordem => ordem.Cliente)
            .Include(ordem => ordem.Itens.OrderBy(item => item.Data))
            .FirstOrDefaultAsync(ordem => ordem.Id == id);
    }

    public async Task<OrdemDeServico> CreateAsync(int clienteId)
    {
        var ordem = new OrdemDeServico
        {
            ClienteId = clienteId,
            DataAbertura = DateTime.Now,
            Pago = false,
            Concluido = false
        };

        await using var transaction = await _context.Database.BeginTransactionAsync();
        _context.OrdensDeServico.Add(ordem);
        await _context.SaveChangesAsync();
        ordem.Codigo = $"OS - {ordem.Id}";
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return ordem;
    }

    public async Task UpdateClienteAsync(OrdemDeServico ordem, int clienteId)
    {
        ordem.ClienteId = clienteId;
        await _context.SaveChangesAsync();
    }

    public async Task AddItemAsync(ItemDeServico item)
    {
        item.Data = DateTime.Now;
        _context.ItensDeServico.Add(item);
        await _context.SaveChangesAsync();
    }

    public async Task<bool> EncerrarAsync(int id)
    {
        var ordem = await _context.OrdensDeServico.FindAsync(id);
        if (ordem == null || ordem.Concluido)
        {
            return false;
        }

        ordem.Concluido = true;
        ordem.DataFechamento = DateTime.Now;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> ReabrirAsync(int id)
    {
        var ordem = await _context.OrdensDeServico.FindAsync(id);
        if (ordem == null || !ordem.Concluido || ordem.Pago)
        {
            return false;
        }

        ordem.Concluido = false;
        ordem.DataFechamento = null;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MarcarComoPagaAsync(int id)
    {
        var ordem = await _context.OrdensDeServico.FindAsync(id);
        if (ordem == null || !ordem.Concluido || ordem.Pago)
        {
            return false;
        }

        ordem.Pago = true;
        await _context.SaveChangesAsync();
        return true;
    }
}
