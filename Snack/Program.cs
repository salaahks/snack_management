using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Snack.Data;
using Snack.Helpers;
using Snack.Repository;
using Snack.Repository.EmployeRepository;
using Snack.Services.EmployeService;
using Snack.Repository.CategorieRepository;
using Snack.Services.CategorieService;
using Snack.Repository.ProduitRepository;
using Snack.Services.ProduitService;
using Snack.Repository.FournisseurRepository;
using Snack.Services.FournisseurService;
using Snack.Repositories;
using Snack.Services;
using Snack.Repository.FactureRepository;
using Snack.Services.FactureService;
using Snack.Services.PdfService;
using QuestPDF.Infrastructure;

using Snack.Services.StockService;
using Snack.Services.Auth;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IAuth, Auth>();
//Employe
builder.Services.AddScoped<IEmployeRepository, EmployeRepository>();
builder.Services.AddScoped<IEmployeService, EmployeService>();
builder.Services.AddScoped<IEmployeAuthService, EmployeAuthService>();
//Categorie
builder.Services.AddScoped<ICategorieRepository, CategorieRepository>();
builder.Services.AddScoped<ICategorieService, CategorieService>();
//Produit
builder.Services.AddScoped<IProduitRepository, ProduitRepository>();
builder.Services.AddScoped<IProduitService, ProduitService>();
//stock
builder.Services.AddScoped<IStockRepository, StockRepository>();
builder.Services.AddScoped<IStockService, StockService>();
builder.Services.AddScoped<ISmsService, VonageSmsService>();
//AuthEmploye
builder.Services.AddScoped<IEmployeAuthService, EmployeAuthService>();
//CommandeFounisseur
builder.Services.AddScoped<ICommandeFournisseurRepository, CommandeFournisseurRepository>();
builder.Services.AddScoped<ICommandeFournisseurService, CommandeFournisseurService>();
//Fournisseur
builder.Services.AddScoped<IFournisseurRepository, FournisseurRepository>();
builder.Services.AddScoped<IFournisseurService, FournisseurService>();
//Commande
builder.Services.AddScoped<ICommandeRepository, CommandeRepository>();
builder.Services.AddScoped<ICommandeService, CommandeService>();
//paiement
builder.Services.AddScoped<IPaiementRepository, PaiementRepository>();
builder.Services.AddScoped<IPaiementService, PaiementService>();
//Facture
builder.Services.AddScoped<IFactureRepository, FactureRepository>();
builder.Services.AddScoped<IFactureService, FactureService>();
//FacturePdf
builder.Services.AddScoped<IFacturePdfService, FacturePdfService>();
QuestPDF.Settings.License = QuestPDF.Infrastructure.LicenseType.Community;

builder.Services.AddScoped<JwtLogin>();

builder.Services.AddCors(options =>
{
	options.AddPolicy("AllowFrontend",
		policy => policy.WithOrigins("http://localhost:4200") 
						.AllowAnyHeader()
						.AllowAnyMethod()
						.AllowCredentials());
});

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.Cookie.HttpOnly = true;
		options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
		options.Cookie.SameSite = SameSiteMode.None;
	});
//Session
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(1);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
	options.IdleTimeout = TimeSpan.FromHours(1);
	options.Cookie.HttpOnly = true;
	options.Cookie.IsEssential = true;
});

builder.Services.AddHttpContextAccessor(); // pour accéder à HttpContext partout

builder.Services.AddDbContext<DbConnexion>(options =>
options.UseSqlServer(builder.Configuration.GetConnectionString("ConnectionSql")));

builder.Services.AddStackExchangeRedisCache(options =>
{
    options.Configuration = "localhost:6379"; 
    options.InstanceName = "SnackApp_";
});


var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseSession();

app.UseCors("AllowFrontend");
app.UseSession();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();