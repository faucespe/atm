using System;
using System.Collections.Generic;

namespace atm_api.Data.Models;

public partial class TransactionType
{
    public int Id { get; set; }

    public string Type { get; set; } = null!;

    public virtual ICollection<Transaction> Transaction { get; set; } = new List<Transaction>();
}
