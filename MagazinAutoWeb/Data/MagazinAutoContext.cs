using MagazinAutoWeb.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MagazinAutoWeb.Data
{
    // Aici este cheia: moștenim IdentityDbContext și îi dăm ApplicationUser
    public class MagazinAutoContext : IdentityDbContext<ApplicationUser>
    {
        public MagazinAutoContext(DbContextOptions<MagazinAutoContext> options) : base(options) { }

        public DbSet<Categorie> Categorii { get; set; }
        public DbSet<Produs> Produse { get; set; }
        public DbSet<Furnizor> Furnizori { get; set; }
        public DbSet<Comanda> Comenzi { get; set; }
        public DbSet<DetaliiComanda> DetaliiComenzi { get; set; }
        public DbSet<Recenzie> Recenzii { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Rezolvăm precizia pentru prețuri și totaluri
            builder.Entity<Produs>().Property(p => p.Pret).HasColumnType("decimal(18,2)");
            builder.Entity<Comanda>().Property(p => p.Total).HasColumnType("decimal(18,2)");
            builder.Entity<DetaliiComanda>().Property(p => p.PretUnitar).HasColumnType("decimal(18,2)");
        }
    }
}