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
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Clan>(e =>
            {
                e.Property(x => x.Ime).HasMaxLength(50).IsRequired();
                e.Property(x => x.Prezime).HasMaxLength(50).IsRequired();
                e.Property(x => x.Jmbg).HasMaxLength(13).IsRequired();
                e.Property(x => x.Email).HasMaxLength(100).IsRequired();
                e.Property(x => x.BrojTelefona).HasMaxLength(20).IsRequired();
            });
        }
    }
}