using System;
using System.Collections.Generic;

namespace atm_api.Data.Models;

public partial class Account
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public decimal Balance { get; set; }

    public virtual ICollection<Transaction> Transaction { get; set; } = new List<Transaction>();
}
