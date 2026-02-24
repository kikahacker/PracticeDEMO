using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using AvaloniaApplication4.Models;
using System;
using System.IO;

namespace AvaloniaApplication4.Windows.Controls;

public partial class ProductControl : UserControl
{
    public Product _product { get;private set; }
    public ProductControl()
    {
        InitializeComponent();
    }
    public void SetData(Product product)
    {
        _product = product;
        txtName.Text = $"{product.Category.CategoryName} | {product.ProductName}";
        txtDescription.Text = $"Описание товара: {product.Description}";
        txtManufacturer.Text = $"Производитель: {product.Manufacturer.ManufacturerName}";
        txtSuppier.Text = $"Поставщик: {product.Supplier.SupplierName}";
        if (product.Discount != 0)
        {
            txtPrice.Text = $"{product.Price}";
            txtPrice.TextDecorations = TextDecorations.Strikethrough;
            txtPrice.Foreground = Brushes.Red;
            decimal price = product.Price ?? 0m;
            decimal discount = product.Price/100m*product.Discount ?? 0m;
            
            txtnewPrice.Text = $" {(price - discount).ToString("0.00")}";
        }
        txtUnit.Text = $"Единица измерения: {product.Unit}";
        txtQuantity.Text = $"Количество на складе: {product.Quantity}";
        if(product.Quantity == 0)
        {
            txtQuantity.Foreground = new SolidColorBrush(Color.Parse("#5BC0DE"));
        }

        
        SetPhoto(product.PhotoPath);
        if (product.Discount > 15)
        {
            FullCard.Background = new SolidColorBrush(Color.Parse("#2E8B57"));
        }
        txtDiscount.Text = $"Скидка: {product.Discount}%";

    }
    private void SetPhoto(string? photoPath)
    {
        var fallback = new Bitmap(AssetLoader.Open(new Uri("avares://AvaloniaApplication4/Assets/picture.png")));

        if (string.IsNullOrWhiteSpace(photoPath))
        {
            imgPhoto.Source = fallback;
            return;
        }

        // 1) Если это путь к файлу (абсолютный или относительный)
        // относительный будем считать относительно папки приложения
        string diskPath = Path.IsPathRooted(photoPath)
            ? photoPath
            : Path.Combine(AppContext.BaseDirectory, photoPath.Replace("/", Path.DirectorySeparatorChar.ToString()));

        if (File.Exists(diskPath))
        {
            imgPhoto.Source = new Bitmap(diskPath);
            return;
        }

        // 2) Если это старый формат — имя файла в Assets
        // пример: "shoe.png" -> Assets/shoe.png
        try
        {
            imgPhoto.Source = new Bitmap(AssetLoader.Open(
                new Uri($"avares://AvaloniaApplication4/Assets/{photoPath.TrimStart('/')}")));
            return;
        }
        catch
        {
            // ignore
        }

        // 3) fallback
        imgPhoto.Source = fallback;
    }
}