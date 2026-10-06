using Microsoft.EntityFrameworkCore;
using Teretana.Domain;

namespace Teretana.Data
{
    class TeretanaDbContext : DbContext
    {
        public DbSet<Clan> Clan { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=Teretana");
        }
    }
}