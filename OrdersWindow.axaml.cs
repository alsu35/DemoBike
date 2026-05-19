using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BikeApp;

public partial class OrdersWindow : Window
{
    private readonly AppDbContext _context;
    private readonly Account? _user;
    public bool IsAdmin => _user?.Role == "Администратор";

    public OrdersWindow(Account? user)
    {
        InitializeComponent();
        _context = new AppDbContext();
        _user = user;
        _context.Database.EnsureCreated();
        LoadOrders();
        SetupRole();
    }

    // Загрузка заказов
    private void LoadOrders()
    {
        var orders = _context.Orders
            .Include(o => o.PickupPoint)
            .Include(o => o.Client)
            .ToList();
        foreach (var o in orders)
        {
            if (o.OrderDate.HasValue)
                o.OrderDate = o.OrderDate.Value.Date;
            if (o.DeliveryDate.HasValue)
                o.DeliveryDate = o.DeliveryDate.Value.Date;
        }
        OrdersList.ItemsSource = orders;
    }

    // Определение ролей
    private void SetupRole()
    {
        if (_user?.Role == "Администратор")
        {
            AddOrderBtn.IsVisible = true;
        }
        this.DataContext = this;
    }

    // Поиск по тексту
    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    // Фильтр по спискам
    private void StatusFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();

    // Применение фильтров
    private void ApplyFilters()
    {
        var query = _context.Orders
            .Include(o => o.PickupPoint)
            .Include(o => o.Client)
            .AsQueryable();
        
        if (!string.IsNullOrEmpty(SearchBox.Text))
            query = query.Where(o => o.Client != null && o.Client.FullName.ToLower().Contains(SearchBox.Text.ToLower()));
        
        if (StatusFilter.SelectedItem is ComboBoxItem item && !string.IsNullOrEmpty(item.Tag?.ToString()))
            query = query.Where(o => o.Status == item.Tag.ToString());
        
        var orders = query.ToList();
        foreach (var o in orders)
        {
            if (o.OrderDate.HasValue)
                o.OrderDate = o.OrderDate.Value.Date;
            if (o.DeliveryDate.HasValue)
                o.DeliveryDate = o.DeliveryDate.Value.Date;
        }
        OrdersList.ItemsSource = orders;
    }

    // Добавление заказа
    private void AddOrder_Click(object? sender, RoutedEventArgs e)
    {
        var window = new AddEditOrderWindow();
        window.Closed += (s, a) => LoadOrders();
        window.ShowDialog(this);
    }

    // Редактирвоание заказа
    private void EditOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (_user?.Role != "Администратор") return;
        
        if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int id))
        {
            var order = _context.Orders
                .Include(o => o.PickupPoint)
                .Include(o => o.Client)
                .FirstOrDefault(o => o.Id == id);
                
            if (order != null)
            {
                var window = new AddEditOrderWindow(order);
                window.Closed += (s, a) => LoadOrders();
                window.ShowDialog(this);
            }
        }
    }

    // Удаление заказа
    private void DeleteOrder_Click(object? sender, RoutedEventArgs e)
    {
        if (_user?.Role != "Администратор") return;
        
        if (sender is Button btn && btn.Tag != null && int.TryParse(btn.Tag.ToString(), out int id))
        {
            var order = _context.Orders.Find(id);
            if (order != null)
            {
                _context.Orders.Remove(order);
                _context.SaveChanges();
                LoadOrders();
            }
        }
    }

    // Кнопка Назад, переход на страницк Списка продуктов
    private void Back_Click(object? sender, RoutedEventArgs e)
    {
        new ProductsWindow(_user).Show();
        Close();
    }
}