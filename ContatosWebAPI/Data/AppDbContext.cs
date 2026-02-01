using ContatosWebAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace ContatosWebAPI.Data
{
    public class AppDbContext : DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        public DbSet<Contato> Contatos { get; set; }
    }
}
