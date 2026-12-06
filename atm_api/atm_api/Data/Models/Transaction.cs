using System;
using System.Collections.Generic;

namespace atm_api.Data.Models;

public partial class Transaction
{
    public int Id { get; set; }

    public string Description { get; set; } = null!;

    public decimal Amount { get; set; }

    public int AccountId { get; set; }

    public int TransactionTypeId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Account Account { get; set; } = null!;

    public virtual TransactionType TransactionType { get; set; } = null!;
}
