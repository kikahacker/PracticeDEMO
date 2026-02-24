using Avalonia.Controls;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Models;
using AvaloniaApplication4.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class MainWindow : Window
{
    private User? _user;

    public MainWindow()
    {
        InitializeComponent();
        _user = null;

        SetupSearch();
        ApplyRoleUi();
        ReloadProducts();
    }

    public MainWindow(User user)
    {
        _user = user;

        InitializeComponent();

        SetupSearch();
        ApplyRoleUi();
        ReloadProducts();

        if (!string.IsNullOrWhiteSpace(_user.Fio))
            FIO.Text = _user.Fio;
    }

    private void SetupSearch()
    {
        // если контрол не найден — просто молча выходим
        if (this.FindControl<ProductSearchControl>("ProductSearch") is ProductSearchControl s)
        {
            s.FilterChanged += ReloadProducts;
        }
    }

    private void ApplyRoleUi()
    {
        var role = _user?.Role?.Role1?.ToLower() ?? "";

        bool isGuest = _user is null;
        bool isClient = role.Contains("клиент");
        bool isManager = role.Contains("менедж");
        bool isAdmin = role.Contains("админ");

        // поиск/фильтр/сортировка — только менеджер/админ
        if (this.FindControl<ProductSearchControl>("ProductSearch") is ProductSearchControl s)
            s.IsVisible = isManager || isAdmin;

        // добавление/редактирование товаров — только админ (можно расширить на менеджера если надо)
        if (this.FindControl<Button>("AddProductBtn") is Button addProdBtn)
            addProdBtn.IsVisible = isAdmin;

        // заказы видны менеджеру и админу
        if (this.FindControl<Button>("OrdersBtn") is Button ordersBtn)
            ordersBtn.IsVisible = isManager || isAdmin;

        if (this.FindControl<Button>("AddOrderBtn") is Button addOrderBtn)
            addOrderBtn.IsVisible = isManager || isAdmin;

        // FIO в гостевом режиме не показываем
        if (isGuest)
            FIO.IsVisible = false;
    }

    private void ReloadProducts()
    {
        var query = Helper.Database.Products
            .Include(p => p.Category)
            .Include(p => p.Supplier)
            .Include(p => p.Manufacturer)
            .AsQueryable();

        var role = _user?.Role?.Role1?.ToLower() ?? "";
        bool canSearch = role.Contains("менедж") || role.Contains("админ");

        string searchText = "";
        int? supplierId = null;
        ProductSearchControl.StockSortDirection sort = ProductSearchControl.StockSortDirection.None;

        if (canSearch && this.FindControl<ProductSearchControl>("ProductSearch") is ProductSearchControl s)
        {
            searchText = s.SearchText.Trim().ToLower();
            supplierId = s.SelectedSupplierId;
            sort = s.SortDirection;
        }

        // фильтр по поставщику
        if (canSearch && supplierId.HasValue)
            query = query.Where(p => p.SupplierId == supplierId.Value);

        // полнотекстовый поиск по строковым полям
        if (canSearch && !string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(p =>
                (p.Article ?? "").ToLower().Contains(searchText) ||
                (p.ProductName ?? "").ToLower().Contains(searchText) ||
                (p.Unit ?? "").ToLower().Contains(searchText) ||
                (p.Description ?? "").ToLower().Contains(searchText) ||
                (p.Supplier != null && (p.Supplier.SupplierName ?? "").ToLower().Contains(searchText)) ||
                (p.Manufacturer != null && (p.Manufacturer.ManufacturerName ?? "").ToLower().Contains(searchText)) ||
                (p.Category != null && (p.Category.CategoryName ?? "").ToLower().Contains(searchText))
            );
        }

        // сортировка по количеству на складе
        query = sort switch
        {
            ProductSearchControl.StockSortDirection.Asc => query.OrderBy(p => p.Quantity),
            ProductSearchControl.StockSortDirection.Desc => query.OrderByDescending(p => p.Quantity),
            _ => query.OrderBy(p => p.ProductId)
        };

        var products = query.ToList();

        productList.Items.Clear();
        foreach (var product in products)
        {
            var oneProduct = new ProductControl();
            oneProduct.SetData(product);
            productList.Items.Add(oneProduct);
        }
    }

    private void Add_product(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var prod = new Product();
        var addProductWindow = new AddProduct("add", _user ?? new User(), prod);
        addProductWindow.Show();
        Close();
    }

    private void Select_Product(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        // редактирование — только админ
        var role = _user?.Role?.Role1?.ToLower() ?? "";
        bool isAdmin = role.Contains("админ");
        if (!isAdmin) return;

        if (productList.SelectedItem is ProductControl pc && pc._product is not null)
        {
            var editProductWindow = new AddProduct("edit", _user ?? new User(), pc._product);
            editProductWindow.Show();
            Close();
        }
    }

    private void OpenOrders(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var w = _user is null ? new OrdersWindow() : new OrdersWindow(_user);
        w.Show();
        Close();
    }

    private void AddOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var w = _user is null ? new OrderEditWindow() : new OrderEditWindow(_user);
        w.Show();
        Close();
    }
}
