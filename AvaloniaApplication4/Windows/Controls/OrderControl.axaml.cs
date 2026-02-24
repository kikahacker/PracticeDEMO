using Avalonia.Controls;
using AvaloniaApplication4.Models;
using System;
using System.Linq;

namespace AvaloniaApplication4.Windows.Controls;

public partial class OrderControl : UserControl
{
    public Order? Order { get; private set; }

    public OrderControl()
    {
        InitializeComponent();
    }

    protected override void OnDataContextChanged(EventArgs e)
    {
        base.OnDataContextChanged(e);

        if (DataContext is Order o)
            SetData(o);
    }

    public void SetData(Order order)
    {
        Order = order;

        // Артикулы заказа
        var articles = order.OrderItems?
            .Where(i => i.Product != null)
            .Select(i => i.Product!.Article ?? "?")
            .Distinct()
            .ToList() ?? new();

        ArticlesText.Text = articles.Count == 0
            ? (order.OrderNumber ?? "Заказ")
            : string.Join(", ", articles);

        // Статус
        StatusText.Text = order.Status?.StatusName is null
            ? "Статус: —"
            : $"Статус: {order.Status.StatusName}";

        // Адрес
        var address = order.Address?.Address1 ?? "—";
        AddressText.Text = $"Адрес: {address}";

        // Дата заказа
        OrderDateText.Text = order.OrderDate.HasValue
            ? $"Дата заказа: {order.OrderDate.Value:dd.MM.yyyy}"
            : "Дата заказа: —";

        // Дата доставки
        DeliveryDateText.Text = order.DeliveryDate.HasValue
            ? $"{order.DeliveryDate.Value:dd.MM.yyyy}"
            : "—";
    }
}