using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Snack.Models;
using Microsoft.EntityFrameworkCore;
using Snack.Data;

namespace Snack.Services.PdfService
{
    public class FacturePdfService : IFacturePdfService
    {
        private readonly DbConnexion _context;

        public FacturePdfService(DbConnexion context)
        {
            _context = context;
        }

        public byte[] GenererPdf(Facture facture)
        {
            var imagePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Paradis.jpg");

            // Charger la commande avec les produits
            var commande = _context.Commandes
                .Include(c => c.CommandeProduits)
                    .ThenInclude(cp => cp.Produit)
                .FirstOrDefault(c => c.IdCommande == facture.IdCommande);

            // 🔢 Calcul automatique du total
            double montantTotal = commande.CommandeProduits
                .Sum(cp => cp.Quantite * cp.Produit.Prix);

            return Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);
                    page.Content().Column(col =>
                    {
                        // ✅ En-tête : logo + nom entreprise
                        col.Item().Row(row =>
                        {
                            if (File.Exists(imagePath))
                            {
                                row.ConstantItem(80).Height(60).Image(imagePath);
                            }
                            row.RelativeItem().Column(inner =>
                            {
                                inner.Item().Text("Paradis Food").FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                                inner.Item().Text("Facture").FontSize(18).Italic();
                            });
                        });

                        col.Item().LineHorizontal(1).LineColor(Colors.Grey.Medium);

                        // ✅ Infos de la facture
                        col.Item().PaddingTop(10).Text($"Facture #{facture.IdFacture}").FontSize(20).Bold();
                        col.Item().Text($"NumCommande : {facture.IdCommande}");
                        col.Item().Text($"Date : {facture.DateFacture:dd/MM/yyyy HH:mm}");
                        
                        col.Item().Text($"Mode de paiement : {facture.ModePaiement}");
                        col.Item().Text($"Statut : {facture.StatutPaiement}");

                        // ✅ Tableau des produits
                        col.Item().PaddingTop(20).Text("Détails des produits").FontSize(16).Bold();
                        col.Item().Table(table =>
                        {
                            table.ColumnsDefinition(columns =>
                            {
                                columns.RelativeColumn(4); // Produit
                                columns.RelativeColumn(2); // Quantité
                                columns.RelativeColumn(2); // Prix unitaire
                                columns.RelativeColumn(2); // Total
                            });

                            table.Header(header =>
                            {
                                header.Cell().Element(CellStyle).Text("Produit").Bold();
                                header.Cell().Element(CellStyle).AlignCenter().Text("Quantité").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Prix").Bold();
                                header.Cell().Element(CellStyle).AlignRight().Text("Total").Bold();
                            });

                            foreach (var produit in commande.CommandeProduits)
                            {
                                double totalProduit = produit.Quantite * produit.Produit.Prix;

                                table.Cell().Element(CellStyle).Text(produit.Produit.Libelle);
                                table.Cell().Element(CellStyle).AlignCenter().Text(produit.Quantite.ToString());
                                table.Cell().Element(CellStyle).AlignRight().Text($"{produit.Produit.Prix:N2} MAD");
                                table.Cell().Element(CellStyle).AlignRight().Text($"{totalProduit:N2} MAD");
                            }

                            // ✅ Total calculé automatiquement
                            table.Footer(footer =>
                            {
                                footer.Cell().ColumnSpan(3).AlignRight().Text("Total :").Bold();
                                footer.Cell().AlignRight().Text($"{montantTotal:N2} MAD").Bold();
                            });
                        });

                        // ✅ Message de fin
                        col.Item().PaddingTop(30).AlignCenter().Text("Merci pour votre visite !")
                            .FontSize(16).FontColor(Colors.Green.Medium).Bold();
                    });
                });
            }).GeneratePdf();
        }


        private IContainer CellStyle(IContainer container)
        {
            return container.PaddingVertical(5).PaddingHorizontal(2).BorderBottom(1).BorderColor(Colors.Grey.Lighten2);
        }
    }
}
