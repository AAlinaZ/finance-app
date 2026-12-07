namespace FinanceApp.Models;

public class TransactionDto
{
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Type { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string? Comment { get; set; }
}