using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class OrderEditWindow : Window
{
    private readonly User? _user;
    private readonly Order _order;

    private sealed class ComboItem<T>
    {
        public T? Value { get; init; }
        public string Title { get; init; } = string.Empty;
        public override string ToString() => Title;
    }

    private sealed class OrderItemVm
    {
        public OrderItem Item { get; init; } = null!;
        public string Title { get; init; } = string.Empty;
        public override string ToString() => Title;
    }

    public OrderEditWindow()
    {
        InitializeComponent();
        _order = new Order
        {
            OrderDate = DateOnly.FromDateTime(DateTime.Now),
            DeliveryDate = DateOnly.FromDateTime(DateTime.Now)
        };

        InitLookups();
        FillForm();
        RefreshItems();
    }

    public OrderEditWindow(Order order)
    {
        InitializeComponent();
        _order = LoadOrder(order.OrderId);

        InitLookups();
        FillForm();
        RefreshItems();
    }

    public OrderEditWindow(User user, Order? order = null)
    {
        _user = user;

        InitializeComponent();
        _order = order is null
            ? new Order
            {
                UserId = user.UserId,
                OrderDate = DateOnly.FromDateTime(DateTime.Now),
                DeliveryDate = DateOnly.FromDateTime(DateTime.Now)
            }
            : LoadOrder(order.OrderId);

        InitLookups();
        FillForm();
        RefreshItems();
    }

    private void ShowNotification(string text, NotificationType type)
    {
        var noti = new WindowNotificationManager(this)
        {
            Position = NotificationPosition.BottomCenter
        };
        noti.Show(new Notification(type == NotificationType.Error ? "Ошибка" : "Ок", text, type));
    }

    private Order LoadOrder(int id) =>
        Helper.Database.Orders
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .Include(o => o.Status)
            .Include(o => o.Address)
            .First(o => o.OrderId == id);

    private void InitLookups()
    {
        // статусы
        var statuses = Helper.Database.OrderStatuses
            .OrderBy(s => s.StatusName)
            .ToList();

        StatusBox.ItemsSource = statuses.Select(s => new ComboItem<OrderStatus>
        {
            Value = s,
            Title = s.StatusName ?? $"Статус #{s.StatusId}"
        }).ToList();

        // адреса
        var addresses = Helper.Database.Addresses
            .OrderBy(a => a.Address1)
            .ToList();

        AddressBox.ItemsSource = addresses.Select(a => new ComboItem<Address>
        {
            Value = a,
            Title = a.Address1 ?? $"Адрес #{a.AddressId}"
        }).ToList();

        // товары
        var products = Helper.Database.Products
            .OrderBy(p => p.ProductName)
            .ToList();

        ProductBox.ItemsSource = products.Select(p => new ComboItem<Product>
        {
            Value = p,
            Title = $"{p.Article} — {p.ProductName}"
        }).ToList();
    }

    private void FillForm()
    {
        Title = _order.OrderId == 0 ? "Создание заказа" : "Редактирование заказа";

        OrderNumberBox.Text = _order.OrderNumber ?? "";

        if (_order.OrderDate.HasValue)
            OrderDatePicker.SelectedDate = _order.OrderDate.Value.ToDateTime(TimeOnly.MinValue);

        if (_order.DeliveryDate.HasValue)
            DeliveryDatePicker.SelectedDate = _order.DeliveryDate.Value.ToDateTime(TimeOnly.MinValue);

        // выбрать статус
        if (_order.StatusId.HasValue && StatusBox.ItemsSource is IEnumerable<ComboItem<OrderStatus>> ss)
            StatusBox.SelectedItem = ss.FirstOrDefault(x => x.Value?.StatusId == _order.StatusId);

        // выбрать адрес
        if (_order.AddressId.HasValue && AddressBox.ItemsSource is IEnumerable<ComboItem<Address>> aa)
            AddressBox.SelectedItem = aa.FirstOrDefault(x => x.Value?.AddressId == _order.AddressId);
    }

    private void RefreshItems()
    {
        var vms = _order.OrderItems
            .Select(oi => new OrderItemVm
            {
                Item = oi,
                Title = $"{oi.Product?.Article ?? "?"} — {oi.Product?.ProductName ?? "Товар"} x{oi.Quantity ?? 1}"
            })
            .ToList();

        ItemsList.ItemsSource = vms;
    }

    private void AddItem(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ProductBox.SelectedItem is not ComboItem<Product> p || p.Value is null)
        {
            ShowNotification("Выберите товар.", NotificationType.Warning);
            return;
        }

        if (!int.TryParse(QtyBox.Text, out int qty) || qty <= 0)
        {
            ShowNotification("Введите корректное количество (число больше 0).", NotificationType.Warning);
            return;
        }

        var existing = _order.OrderItems.FirstOrDefault(x => x.ProductId == p.Value.ProductId);
        if (existing is not null)
        {
            existing.Quantity = (existing.Quantity ?? 0) + qty;
        }
        else
        {
            _order.OrderItems.Add(new OrderItem
            {
                ProductId = p.Value.ProductId,
                Product = p.Value,
                Quantity = qty
            });
        }

        QtyBox.Text = "";
        RefreshItems();
        ShowNotification("Товар добавлен в заказ.", NotificationType.Success);
    }

    private void RemoveItem(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not OrderItemVm vm)
        {
            ShowNotification("Выберите товар в списке.", NotificationType.Warning);
            return;
        }

        // доп.проверка: вдруг товара нет
        if (!_order.OrderItems.Contains(vm.Item))
        {
            ShowNotification("Товар не найден в заказе.", NotificationType.Error);
            return;
        }

        _order.OrderItems.Remove(vm.Item);

        // если уже сохранено в БД — удаляем из контекста тоже
        if (vm.Item.OrderItemId != 0)
            Helper.Database.OrderItems.Remove(vm.Item);

        RefreshItems();
        ShowNotification("Товар удалён из заказа.", NotificationType.Success);
    }

    private void Save(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        _order.OrderNumber = OrderNumberBox.Text;

        if (StatusBox.SelectedItem is ComboItem<OrderStatus> st && st.Value is not null)
            _order.StatusId = st.Value.StatusId;
        else
        {
            ShowNotification("Выберите статус заказа.", NotificationType.Warning);
            return;
        }

        if (AddressBox.SelectedItem is ComboItem<Address> ad && ad.Value is not null)
            _order.AddressId = ad.Value.AddressId;
        else
        {
            ShowNotification("Выберите адрес доставки.", NotificationType.Warning);
            return;
        }

        if (OrderDatePicker.SelectedDate.HasValue)
            _order.OrderDate = DateOnly.FromDateTime(OrderDatePicker.SelectedDate.Value.Date);

        if (DeliveryDatePicker.SelectedDate.HasValue)
            _order.DeliveryDate = DateOnly.FromDateTime(DeliveryDatePicker.SelectedDate.Value.Date);

        // необязательная проверка: дата доставки не раньше даты заказа
        if (_order.OrderDate.HasValue && _order.DeliveryDate.HasValue
            && _order.DeliveryDate.Value < _order.OrderDate.Value)
        {
            ShowNotification("Дата доставки не может быть раньше даты заказа.", NotificationType.Warning);
            return;
        }

        if (_order.OrderId == 0)
            Helper.Database.Orders.Add(_order);

        try
        {
            Helper.Database.SaveChanges();
            ShowNotification("Заказ сохранён.", NotificationType.Success);
        }
        catch (Exception ex)
        {
            ShowNotification($"Ошибка сохранения: {ex.Message}", NotificationType.Error);
            return;
        }

        // назад к списку
        var w = _user is null ? new OrdersWindow() : new OrdersWindow(_user);
        w.Show();
        Close();
    }

    private void Back(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var w = _user is null ? new OrdersWindow() : new OrdersWindow(_user);
        w.Show();
        Close();
    }
}