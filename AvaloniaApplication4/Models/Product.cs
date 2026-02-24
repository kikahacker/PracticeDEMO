using System;
using System.Collections.Generic;

namespace AvaloniaApplication4.Models;

public partial class Product
{
    public int ProductId { get; set; }

    public string? Article { get; set; }

    public string? ProductName { get; set; }

    public string? Unit { get; set; }

    public decimal? Price { get; set; }

    public decimal? Discount { get; set; }

    public int? Quantity { get; set; }

    public string? Description { get; set; }

    public string? PhotoPath { get; set; }

    public int? SupplierId { get; set; }

    public int? ManufacturerId { get; set; }

    public int? CategoryId { get; set; }

    public virtual Category? Category { get; set; }

    public virtual Manufacturer? Manufacturer { get; set; }

    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    public virtual Supplier? Supplier { get; set; }
}
