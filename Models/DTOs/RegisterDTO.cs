using System.ComponentModel.DataAnnotations;

namespace app_bank.Models.DTOs;

public class RegisterDTO
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;

    [Required, MaxLength(14)]
    public string Document { get; set; } = null!;

    [Required, MaxLength(255)]
    public string Email { get; set; } = null!;

    [Required, DataType(DataType.Password)]
    public required string Password { get; set; }

    [Required, DataType(DataType.Password)]
    public required string ConfirmPassword { get; set; }

    [Required, DataType(DataType.Password), MaxLength(6)]
    public string TransactionPin { get; set; } = null!;
}
