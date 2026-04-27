using Microsoft.EntityFrameworkCore;
using ParcialProgramacionIsleño.Models;
namespace ParcialProgramacionIsleño.Data
{
    public class AppDBContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=ParcialProg;Trusted_Connection=True;MultipleActiveResultSets=true");
        }

        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Productos> Productos { get; set; }
    }
}
