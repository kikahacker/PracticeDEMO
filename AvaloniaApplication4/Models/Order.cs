using System;
using System.Collections.Generic;

namespace AvaloniaApplication4.Models;

public partial class Order
{
    public int OrderId { get; set; }

    public string? OrderNumber { get; set; }

    public DateOnly? OrderDate { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public int? AddressId { get; set; }

    public int? UserId { get; set; }

    public string? PickupCode { get; set; }

    public int? StatusId { get; set; }

    public virtual Address? Address { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual OrderStatus? Status { get; set; }

    public virtual User? User { get; set; }
}
