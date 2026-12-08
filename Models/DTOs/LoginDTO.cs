using System.ComponentModel.DataAnnotations;

namespace app_bank.Models.DTOs;

public class LoginDTO
{
    [Required, MaxLength(255)]
    public required string Username {  get; set; }
    [Required, DataType(DataType.Password)]
    public required string Password {  get; set; }

}
