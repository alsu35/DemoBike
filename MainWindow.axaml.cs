using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace BikeApp;

public partial class MainWindow : Window
{
    private readonly AppDbContext _context;

    public MainWindow()
    {
        InitializeComponent();
        _context = new AppDbContext();
        _context.Database.EnsureCreated();
        _context.Accounts.Load();
    }

    private void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var email = EmailTextBox.Text?.Trim() ?? "";
        var password = PasswordTextBox.Text ?? "";

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            RoleText.Text = "Введите email и пароль";
            return;
        }

        var user = _context.Accounts.FirstOrDefault(a => 
            a.Email == email && a.Password == password);
        
        if (user != null)
        {
            new ProductsWindow(user).Show();
            Close();
        }
        else
        {
            RoleText.Text = "Неверный email или пароль";
        }
    }

    private void GuestButton_Click(object? sender, RoutedEventArgs e)
    {
        new ProductsWindow(null).Show();
        Close();
    }
}