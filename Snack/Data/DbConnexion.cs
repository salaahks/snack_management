using Microsoft.EntityFrameworkCore;
using Snack.Models;

namespace Snack.Data
{
	public class DbConnexion : DbContext
	{
		public DbConnexion(DbContextOptions<DbConnexion> options) : base(options)
		{
		}
		public DbSet<Admin> Admins { get; set; }
		public DbSet<Categorie> Categories { get; set; }
		public DbSet<Client> Clients { get; set; }
		public DbSet<Commande> Commandes { get; set; }
		public DbSet<CommandeFournisseur> CommandeFournisseurs { get; set; }
		public DbSet<CommandeProduit> CommandeProduits { get; set; }
		public DbSet<Employe> Employes { get; set; }
		public DbSet<Facture> Factures { get; set; }
		public DbSet<Fournisseur> Fournisseurs { get; set; }
		public DbSet<Paiement> Paiements { get; set; }
		public DbSet<Produit> Produits { get; set; }
		public DbSet<Stock> Stocks { get; set; }
		public DbSet<CommandeHistory> CommandeHistories { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Admin>(entity => { entity.HasIndex(e => e.Login).IsUnique(); });
			// Relation Many-to-Many entre Commande et Produit via CommandeProduit
			modelBuilder.Entity<CommandeProduit>()
				.HasKey(cp => new { cp.IdCommande, cp.IdProduit });

			modelBuilder.Entity<CommandeProduit>()
				.HasOne(cp => cp.Commande)
				.WithMany(c => c.CommandeProduits)
				.HasForeignKey(cp => cp.IdCommande)
				.OnDelete(DeleteBehavior.Cascade);
			base.OnModelCreating(modelBuilder);


			// Relation One-to-One entre Commande et Facture
			modelBuilder.Entity<Facture>()
				.HasOne(f => f.Commande)
				.WithOne(c => c.Facture)
				.HasForeignKey<Facture>(f => f.IdCommande);
		}
	}
}
