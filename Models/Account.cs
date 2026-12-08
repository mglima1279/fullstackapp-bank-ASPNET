using System;
using System.Collections.Generic;

namespace app_bank.Models;

public partial class Account
{
    public int Id { get; set; }

    public int User { get; set; }

    public decimal? Balance { get; set; }

    public virtual ICollection<Transaction> TransactionFromAccountNavigations { get; set; } = new List<Transaction>();

    public virtual ICollection<Transaction> TransactionToAccountNavigations { get; set; } = new List<Transaction>();

    public virtual User? UserNavigation { get; set; } = null!;
}
