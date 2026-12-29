using Microsoft.EntityFrameworkCore;
using YankeeHub.Data;
using YankeeHub.Models;

namespace YankeeHub.Services;

public class ClienteService
{
    private readonly YankeeHubContext _context;

    public ClienteService(YankeeHubContext context)
    {
        _context = context;
    }

    public Task<List<Cliente>> GetAllClientesAsync()
    {
        return _context.Clientes
            .AsNoTracking()
            .OrderBy(cliente => cliente.Empresa)
            .ThenBy(cliente => cliente.Responsavel)
            .ToListAsync();
    }

    public Task<Cliente?> GetClienteByIdAsync(int id)
    {
        return _context.Clientes
            .Include(cliente => cliente.OrdensDeServico)
            .FirstOrDefaultAsync(cliente => cliente.Id == id);
    }

    public async Task AddClienteAsync(Cliente cliente)
    {
        _context.Clientes.Add(cliente);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateClienteAsync(Cliente cliente)
    {
        await _context.SaveChangesAsync();
    }
}
