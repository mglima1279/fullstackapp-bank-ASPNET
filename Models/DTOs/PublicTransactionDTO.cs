using app_bank.Models.DTOs.Enums;
using System.ComponentModel.DataAnnotations;

namespace app_bank.Models.DTOs;

public class PublicTransactionDTO
{
    public int Id { get; set; }
    public TransactionType Nature { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = null!;
    public DateTime CreatedAt { get; set; }

}
