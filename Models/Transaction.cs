using System.ComponentModel.DataAnnotations;

namespace FinanceApp.Models;

public class Transaction
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Сумма обязательна")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Сумма должна быть положительной")]
    public decimal Amount { get; set; } //сумма

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public string Type { get; set; } = string.Empty; //доходы расходы

    [Required]
    [MaxLength(50)]
    public string Category { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Comment { get; set; }
}