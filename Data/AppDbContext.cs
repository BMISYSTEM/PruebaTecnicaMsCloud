using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Model;

namespace PruebaTecnica.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<Pais> Paises { get; set; }


        public DbSet<Deportista> Deportistas { get; set; }

        public DbSet<Intentos> Intentos { get; set; }
    }
}
