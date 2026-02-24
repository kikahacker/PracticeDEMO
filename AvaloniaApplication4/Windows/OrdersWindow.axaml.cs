using Avalonia.Controls;
using Avalonia.Controls.Notifications;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class OrdersWindow : Window
{
    private readonly User? _user;

    public OrdersWindow()
    {
        InitializeComponent();
        LoadOrders();
        ApplyRoleUi();
    }

    public OrdersWindow(User user)
    {
        _user = user;
        InitializeComponent();
        LoadOrders();
        ApplyRoleUi();
    }

    private void ShowNotification(string text, NotificationType type)
    {
        var noti = new WindowNotificationManager(this)
        {
            Position = NotificationPosition.BottomCenter
        };
        noti.Show(new Notification(type == NotificationType.Error ? "Ошибка" : "Ок", text, type));
    }

    private void ApplyRoleUi()
    {
        // если ролей нет/гость — всё редактирование скрываем
        var role = _user?.Role?.Role1?.ToLower() ?? "";
        var canEdit = role.Contains("админ") || role.Contains("менедж");

        AddOrderBtn.IsVisible = canEdit;
        EditOrderBtn.IsVisible = canEdit;
        DeleteOrderBtn.IsVisible = canEdit;
    }

    private void LoadOrders()
    {
        var orders = Helper.Database.Orders
            .Include(o => o.Status)
            .Include(o => o.Address)
            .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
            .OrderByDescending(o => o.OrderDate)
            .ToList();

        OrdersList.ItemsSource = orders;
    }

    private Order? GetSelectedOrder()
        => OrdersList.SelectedItem as Order;

    private void Back(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var mw = _user is null ? new MainWindow() : new MainWindow(_user);
        mw.Show();
        Close();
    }

    private void AddOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var w = _user is null ? new OrderEditWindow() : new OrderEditWindow(_user);
        w.Show();
        Close();
    }

    private void EditOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = GetSelectedOrder();
        if (selected is null)
        {
            ShowNotification("Выбери заказ в списке.", NotificationType.Warning);
            return;
        }

        var w = _user is null ? new OrderEditWindow(selected) : new OrderEditWindow(_user, selected);
        w.Show();
        Close();
    }

    private void DeleteOrder(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var selected = GetSelectedOrder();
        if (selected is null)
        {
            ShowNotification("Выбери заказ в списке.", NotificationType.Warning);
            return;
        }

        bool hasItems = Helper.Database.OrderItems.Any(i => i.OrderId == selected.OrderId);
        if (hasItems)
        {
            ShowNotification("Нельзя удалить заказ: в нём есть товары.", NotificationType.Warning);
            return;
        }

        Helper.Database.Orders.Remove(selected);
        Helper.Database.SaveChanges();

        ShowNotification("Заказ удалён.", NotificationType.Success);
        LoadOrders();
    }

    private void OpenByDoubleTap(object? sender, Avalonia.Input.TappedEventArgs e)
    {
        EditOrder(sender, null!);
    }
}