
using Microsoft.EntityFrameworkCore;
using TechNova.Core.Entities;

namespace TechNova.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Chamado> Chamados => Set<Chamado>();
}
