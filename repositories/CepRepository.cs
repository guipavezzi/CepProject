
using Microsoft.EntityFrameworkCore;

public class CepRepository : ICepRepository
{
    private readonly Context _context;
    public CepRepository(Context context)
    {
        _context = context;
    }
    public async Task AddAsync(CepModel model)
    {
        await _context.Cep.AddAsync(model);
        await _context.SaveChangesAsync();
    }

    public async Task<List<CepModel>> GetAllAsync()
    {
        return await _context.Cep.ToListAsync();
    }

    public async Task<List<CepModel>> GetAllCepByUfAsync(string uf)
    {
        return await _context.Cep.Where(c => c.Uf == uf).ToListAsync();
    }

    public Task<CepModel> GetAsync(string cep)
    {
        return _context.Cep.Where(c => c.Cep == cep).FirstOrDefaultAsync();
    }
}