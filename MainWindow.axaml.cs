using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Linq;

namespace BikeApp;

public partial class MainWindow : Window
{
    private readonly AppDbContext _context;

    public MainWindow()
    {
        InitializeComponent();
        _context = new AppDbContext();
        // Автоматическое создание таблиц при первом запуске
        _context.Database.EnsureCreated();
        _context.Accounts.Load();
    }

    private async void LoginButton_Click(object? sender, RoutedEventArgs e)
    {
        var email = EmailTextBox.Text?.Trim() ?? "";
        var password = PasswordTextBox.Text ?? "";

        // Проверка на пустые поля
        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Введите email и пароль", ButtonEnum.Ok);
            await box.ShowWindowDialogAsync(this);
            return;
        }

        // Поиск пользователя в БД по email и паролю
        var user = _context.Accounts.FirstOrDefault(a => 
            a.Email == email && a.Password == password);
        
        if (user != null)
        {
            new ProductsWindow(user).Show();
            Close();
        }
        else
        {
            var box = MessageBoxManager.GetMessageBoxStandard("Ошибка", "Неверный email или пароль", ButtonEnum.Ok);
            await box.ShowWindowDialogAsync(this);
        }
    }

    // Вход без авторизации только просмотр товаров
    private void GuestButton_Click(object? sender, RoutedEventArgs e)
    {
        new ProductsWindow(null).Show();
        Close();
    }
}