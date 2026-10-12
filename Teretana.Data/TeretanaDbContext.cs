using Microsoft.EntityFrameworkCore;
using Teretana.Domain;

namespace Teretana.Data
{
    public class TeretanaDbContext : DbContext
    {
        public DbSet<Clan> Clanovi { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Teretana");
        }
    }
}