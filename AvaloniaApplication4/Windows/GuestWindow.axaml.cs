using Avalonia.Controls;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class GuestWindow : Window
{
    public GuestWindow()
    {
        InitializeComponent();
        LoadProducts();
    }

    private void LoadProducts()
    {
        var products = Helper.Database.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Manufacturer)
            .ToList();

        productList.Items.Clear();
        foreach (var product in products)
        {
            var oneProduct = new ProductControl();
            oneProduct.SetData(product);
            productList.Items.Add(oneProduct);
        }
    }

    private void Back(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var auth = new Authorization();
        auth.Show();
        Close();
    }
}
