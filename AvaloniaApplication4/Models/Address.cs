using System;
using System.Collections.Generic;

namespace AvaloniaApplication4.Models;

public partial class Address
{
    public int AddressId { get; set; }

    public string? Address1 { get; set; }

    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
