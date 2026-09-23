namespace ControleFinanceiro.Models;
public class Gastos
{
    public int Id { get; set; }
    public string? Descricao { get; set; }
    public Decimal Valor { get; set; }
    public DateTime Data { get; set; }
}