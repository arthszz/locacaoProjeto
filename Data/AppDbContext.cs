using locacaoProjeto.Models;
using Microsoft.EntityFrameworkCore;

namespace locacaoProjeto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

             public DbSet<Estoque> Estoques { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
}
}
