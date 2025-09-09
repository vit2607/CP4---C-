
using CP4_FIAP.Data; // Assumindo que ApplicationDbContext está em CP4_FIAP.Data
using Microsoft.EntityFrameworkCore; // Necessário para DbContextOptionsBuilder
using System; // Necessário para DateTime

var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=FIAPCheckpointDB;Trusted_Connection=True;"); // Use a mesma connection string que você definiu em appsettings.json ou configurou no DbContext
var options = optionsBuilder.Options;

// Instancie o DbContext passando as options
using var db = new ApplicationDbContext(options);
Console.WriteLine("Iniciando CP1 FIAP...");

Console.WriteLine("DbContext configurado. Você criará o banco dotnet ef migrations add Inicialvia migrations.");