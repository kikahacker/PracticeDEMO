using Avalonia.Controls;
using AvaloniaApplication4.Context;
using AvaloniaApplication4.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AvaloniaApplication4.Windows;

public partial class Authorization : Window
{
    public Authorization()
    {
        InitializeComponent();
    }

    private void GuestMode(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var guestWindow = new GuestWindow();
        guestWindow.Show();
        Close();
    }

    private void Auth(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        string email = Email.Text?.ToString() ?? "";
        string password = Password.Text?.ToString() ?? "";

        if (email == string.Empty || password == string.Empty)
        {
            Error.Text = "Заполните все поля перед продолжением";
            Error.IsVisible = true;
            return;
        }

        // role нужен для разделения прав
        User? user = Helper.Database.Users
            .Include(u => u.Role)
            .FirstOrDefault(u => u.Email == email);

        if (user != null && user.Password == password)
        {
            Error.IsVisible = false;
            var mainWindow = new MainWindow(user);
            mainWindow.Show();
            Close();
            return;
        }

        Error.Text = "Почта или пароль введен неверно";
        Error.IsVisible = true;
    }
}
