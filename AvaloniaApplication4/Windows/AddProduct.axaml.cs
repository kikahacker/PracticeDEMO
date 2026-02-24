using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using Avalonia.Media.Imaging;
using Avalonia.Platform;
using Avalonia.Platform.Storage;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Models;
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class AddProduct : Window
{
    public ObservableCollection<Category> CategoriesCB { get; set; } = new();
    public ObservableCollection<Manufacturer> ManufacturersCB { get; set; } = new();
    public ObservableCollection<Supplier> SuppliersCB { get; set; } = new();

    private string? _imagePath;
    private User _user = new User();
    public string TitleWindow { get; set; }
    public bool edit = false;
    private Product _product = new Product();
    public AddProduct()
    {
        InitializeComponent();
        DataContext = this;

        foreach (var category in Helper.Database.Categories)
            CategoriesCB.Add(category);

        foreach (var man in Helper.Database.Manufacturers)
            ManufacturersCB.Add(man);

        foreach (var sup in Helper.Database.Suppliers)
            SuppliersCB.Add(sup);

        if (CategoriesCB.Count > 0) CategoryCB.SelectedItem = CategoriesCB[0];
        if (ManufacturersCB.Count > 0) ManufacturerCB.SelectedItem = ManufacturersCB[0];
        if (SuppliersCB.Count > 0) SupplierCB.SelectedItem = SuppliersCB[0];
    }

    public AddProduct(string str, User user,Product product)
    {
        InitializeComponent();
        _user = user;
        if(str == "add")
        {
            InitAdd();
            edit = false;
        }
        else
        {
            InitEdit(product);
            edit = true;
        }
        
    }
    public void InitAdd()
    {
        DeleteButton.IsVisible = false;
        TitleWindow = "Добавление товара";
        Title.Text = "Добавление товара";
        InitializeComponent();
        DataContext = this;

        foreach (var category in Helper.Database.Categories)
            CategoriesCB.Add(category);

        foreach (var man in Helper.Database.Manufacturers)
            ManufacturersCB.Add(man);

        foreach (var sup in Helper.Database.Suppliers)
            SuppliersCB.Add(sup);

        if (CategoriesCB.Count > 0) CategoryCB.SelectedItem = CategoriesCB[0];
        if (ManufacturersCB.Count > 0) ManufacturerCB.SelectedItem = ManufacturersCB[0];
        if (SuppliersCB.Count > 0) SupplierCB.SelectedItem = SuppliersCB[0];
    }
    public void InitEdit(Product product)
    {
        InitializeComponent();
        DeleteButton.IsVisible = true;
        _product = product;
        TitleWindow = "Редактирование товара";
        Title.Text = "Редактирование товара";
        addOrEdit.Text = "Сохранить";
        DataContext = this;
        foreach (var category in Helper.Database.Categories)
            CategoriesCB.Add(category);

        foreach (var man in Helper.Database.Manufacturers)
            ManufacturersCB.Add(man);

        foreach (var sup in Helper.Database.Suppliers)
            SuppliersCB.Add(sup);

        CategoryCB.SelectedItem = CategoriesCB.FirstOrDefault(c=>c.CategoryId == product.CategoryId);
        ManufacturerCB.SelectedItem = ManufacturersCB.FirstOrDefault(m => m.ManufacturerId== product.ManufacturerId);
        SupplierCB.SelectedItem = SuppliersCB.FirstOrDefault(s => s.SupplierId == product.SupplierId);
        NameTB.Text = product.ProductName;
        ArticleTB.Text = product.Article;
        PriceNUD.Text = product.Price.ToString();
        QuantityNUD.Text = product.Quantity.ToString();
        DiscountNUD.Text = product.Discount.ToString();
        DescriptionTB.Text = product.Description;
        UnitTB.Text = product.Unit;
        SetPhoto(product.PhotoPath);
    }

    

    
    private async void PickImage_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var topLevel = TopLevel.GetTopLevel(this);
        if (topLevel?.StorageProvider is null) return;

        var files = await topLevel.StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions
        {
            Title = "Выберите изображение",
            AllowMultiple = false,
            FileTypeFilter = new[]
            {
            new FilePickerFileType("Images")
            {
                Patterns = new[] { "*.png", "*.jpg", "*.jpeg", "*.bmp" }
            }
        }
        });

        var file = files.FirstOrDefault();
        if (file is null) return;

        var srcPath = file.Path.LocalPath;

        var imagesDir = Path.Combine(AppContext.BaseDirectory, "Images");
        Directory.CreateDirectory(imagesDir);

        var ext = Path.GetExtension(srcPath);
        var newName = $"{Guid.NewGuid()}{ext}";
        var destPath = Path.Combine(imagesDir, newName);

        File.Copy(srcPath, destPath, true);

        _imagePath = Path.Combine("Images", newName).Replace("\\", "/");

        ProductImage.Source = new Bitmap(destPath);
    }

    private void Cancel_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var main = new MainWindow(_user);
        main.Show();
        Close();
    }

    private void Add_product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        
        if (string.IsNullOrWhiteSpace(NameTB.Text) ||
            string.IsNullOrWhiteSpace(ArticleTB.Text) ||
            string.IsNullOrWhiteSpace(DescriptionTB.Text) ||
            string.IsNullOrWhiteSpace(UnitTB.Text) ||
            CategoryCB.SelectedItem is null ||
            ManufacturerCB.SelectedItem is null ||
            SupplierCB.SelectedItem is null ||
            PriceNUD.Value is null ||
            DiscountNUD.Value is null ||
            QuantityNUD.Value is null)
        {
            ShowNotification("Все поля должны быть заполнены", NotificationType.Error);
            return;
        }

        
        var category = (Category)CategoryCB.SelectedItem;
        var manufacturer = (Manufacturer)ManufacturerCB.SelectedItem;
        var supplier = (Supplier)SupplierCB.SelectedItem;

        
        if (QuantityNUD.Value.Value % 1 != 0)
        {
            ShowNotification("Количество должно быть целым", NotificationType.Error);
            return;
        }
        
        if (!edit)
        {
            var product = new Product
            {
                ProductName = NameTB.Text!,
                Article = ArticleTB.Text!,
                Description = DescriptionTB.Text!,
                Price = PriceNUD.Value.Value,
                Discount = DiscountNUD.Value.Value,
                Quantity = (int)QuantityNUD.Value.Value,
                Unit = UnitTB.Text!,
                CategoryId = category.CategoryId,
                ManufacturerId = manufacturer.ManufacturerId,
                SupplierId = supplier.SupplierId,

                PhotoPath = _imagePath

            };
            Helper.Database.Products.Add(product);
            Helper.Database.SaveChanges();
            ShowNotification("Товар добавлен", NotificationType.Success);

            var main = new MainWindow(_user);
            main.Show();
            Close();
        }
        else
        {
            _product.ProductName = NameTB.Text!;
            _product.Article = ArticleTB.Text!;
            _product.Description = DescriptionTB.Text!;
            _product.Price = PriceNUD.Value.Value;
            _product.Discount = DiscountNUD.Value.Value;
            _product.Quantity = (int)QuantityNUD.Value.Value;
            _product.Unit = UnitTB.Text!;
            _product.CategoryId = category.CategoryId;
            _product.ManufacturerId = manufacturer.ManufacturerId;
            _product.SupplierId = supplier.SupplierId;
            _product.PhotoPath = _imagePath;
            Helper.Database.Products.Update(_product);
            Helper.Database.SaveChanges();
            ShowNotification("Товар изменён", NotificationType.Success);
            var main = new MainWindow(_user);
            main.Show();
            Close();
        }

        
    }

    private void ShowNotification(string text, NotificationType type)
    {
        var noti = new WindowNotificationManager(this)
        {
            Position = NotificationPosition.BottomCenter
        };
        noti.Show(new Notification(type == NotificationType.Error ? "Ошибка" : "Ок", text, type));
    }
    private void SetPhoto(string? photoPath)
    {
        var fallback = new Bitmap(AssetLoader.Open(new Uri("avares://AvaloniaApplication4/Assets/picture.png")));

        if (string.IsNullOrWhiteSpace(photoPath))
        {
            ProductImage.Source = fallback;
            return;
        }

        // 1) Если это путь к файлу (абсолютный или относительный)
        // относительный будем считать относительно папки приложения
        string diskPath = Path.IsPathRooted(photoPath)
            ? photoPath
            : Path.Combine(AppContext.BaseDirectory, photoPath.Replace("/", Path.DirectorySeparatorChar.ToString()));

        if (File.Exists(diskPath))
        {
            ProductImage.Source = new Bitmap(diskPath);
            return;
        }

        // 2) Если это старый формат — имя файла в Assets
        // пример: "shoe.png" -> Assets/shoe.png
        try
        {
            ProductImage.Source = new Bitmap(AssetLoader.Open(
                new Uri($"avares://AvaloniaApplication4/Assets/{photoPath.TrimStart('/')}")));
            return;
        }
        catch
        {
            // ignore
        }

        // 3) fallback
        ProductImage.Source = fallback;
    }

    private void Delete_Product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        Helper.Database.Products.Remove(_product);
        Helper.Database.SaveChanges();
        var main = new MainWindow(_user);
        main.Show();
        Close();
    }
}