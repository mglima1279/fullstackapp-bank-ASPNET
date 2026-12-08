using System;
using System.Collections.Generic;

namespace app_bank.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public int FromAccount { get; set; }

    public int ToAccount { get; set; }

    public string Description { get; set; } = null!;

    public DateTime? CreatedAt { get; set; }

    public decimal Amount { get; set; }

    public virtual Account? FromAccountNavigation { get; set; } = null!;

    public virtual Account? ToAccountNavigation { get; set; } = null!;
}
