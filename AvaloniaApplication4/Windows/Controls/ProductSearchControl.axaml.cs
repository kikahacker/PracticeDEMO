using Avalonia.Controls;
using AvaloniaApplication4.Context;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication4.Windows.Controls;

public partial class ProductSearchControl : UserControl
{
    public enum StockSortDirection
    {
        None = 0,
        Asc = 1,
        Desc = 2
    }

    private sealed class SupplierOption
    {
        public int? SupplierId { get; init; }
        public string Title { get; init; } = string.Empty;
        public override string ToString() => Title;
    }

    public event Action? FilterChanged;

    public string SearchText => SearchBox.Text ?? string.Empty;
    public int? SelectedSupplierId => (SupplierBox.SelectedItem as SupplierOption)?.SupplierId;

    // индексы совпадают с enum
    public StockSortDirection SortDirection =>
        (StockSortDirection)(SortBox.SelectedIndex < 0 ? 0 : SortBox.SelectedIndex);

    public ProductSearchControl()
    {
        InitializeComponent();

        BuildSortOptions();
        BuildSupplierOptions();

        // без Reactive: реагируем на изменения Text напрямую
        SearchBox.PropertyChanged += (_, e) =>
        {
            if (e.Property == TextBox.TextProperty)
                RaiseChanged();
        };

        SupplierBox.SelectionChanged += (_, __) => RaiseChanged();
        SortBox.SelectionChanged += (_, __) => RaiseChanged();
    }

    private void BuildSortOptions()
    {
        SortBox.ItemsSource = new List<string>
        {
            "Без сортировки",
            "Кол-во на складе (по возрастанию)",
            "Кол-во на складе (по убыванию)"
        };
        SortBox.SelectedIndex = 0;
    }

    private void BuildSupplierOptions()
    {
        var suppliers = Helper.Database.Suppliers
            .OrderBy(s => s.SupplierName)
            .ToList();

        var items = new List<SupplierOption>
        {
            new() { SupplierId = null, Title = "Все поставщики" }
        };

        items.AddRange(suppliers.Select(s => new SupplierOption
        {
            SupplierId = s.SupplierId,
            Title = s.SupplierName ?? $"Поставщик #{s.SupplierId}"
        }));

        SupplierBox.ItemsSource = items;
        SupplierBox.SelectedIndex = 0;
    }

    private void RaiseChanged() => FilterChanged?.Invoke();
}
