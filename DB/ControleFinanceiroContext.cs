using Microsoft.EntityFrameworkCore;
using ControleFinanceiro.Models;


namespace ControleFinanceiro.BD;
public class ControleFinanceiroContext : DbContext
{
    public ControleFinanceiroContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Gastos> Gastos { get; set; }
    public DbSet<Pessoa> Pessoa { get; set; }
    public DbSet<Cartoes> Cartoes { get; set; }

}
