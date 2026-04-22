using ProjetoCarro.Models;
using Microsoft.EntityFrameworkCore;

namespace ProjetoCarro.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Fabricante> Fabricantes { get; set; }
    public DbSet<Carro> Carros { get; set; }
}