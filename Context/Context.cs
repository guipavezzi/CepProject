using Microsoft.EntityFrameworkCore;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> opt) : base (opt)
    {
        
    }

    public DbSet<CepModel> Cep { get; set; }
}