using ControleFinanceiro.BD;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ControleFinanceiro.Factories;

public class DbContextFactory : IDesignTimeDbContextFactory<ControleFinanceiroContext>
{
    public ControleFinanceiroContext CreateDbContext(string[] args)
    {
        var config = new ConfigurationBuilder()
            .SetBasePath(Directory.GetCurrentDirectory())
            .AddJsonFile("appsettings.json", optional: false)
            .Build();

        var connectionString = config.GetConnectionString("DefaultConnection");

        var optionsBuilder = new DbContextOptionsBuilder<ControleFinanceiroContext>();
        optionsBuilder.UseNpgsql(connectionString
            ?? throw new InvalidOperationException("Connection string not found in appsettings.json."));

        return new ControleFinanceiroContext(optionsBuilder.Options);
    }
}