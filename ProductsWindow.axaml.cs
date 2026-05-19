using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace BikeApp;

public partial class ProductsWindow : Window
{
    private readonly AppDbContext _context;
    private readonly Account? _user;
    private AddEditProductWindow? _editWindow;
    public bool IsAdmin => _user?.Role == "Администратор";

    public ProductsWindow(Account? user)
    {
        InitializeComponent();
        _context = new AppDbContext();
        _user = user;
        _context.Database.EnsureCreated();
        _context.Products.Load();
        LoadProducts();
        SetupRole();
    }

    // Вывод всех товаров
    private void LoadProducts()
    {
        var products = _context.Products.ToList();
        foreach (var p in products)
        {
            if (!string.IsNullOrEmpty(p.Image) && !p.Image.StartsWith("avares://"))
                p.Image = $"avares://BikeApp/Assets/{p.Image}";
        }
        ProductsList.ItemsSource = products;
    }

    // Определение ролей
    private void SetupRole()
    {
        if (_user == null)
        {
            RoleText.Text = "Режим: Гость";
            return;
        }

        RoleText.Text = $"{_user.FullName} ({_user.Role})";

        if (_user.Role == "Менеджер" || _user.Role == "Администратор")
        {
            SearchBox.IsVisible = true;
            DiscountFilter.IsVisible = true;
            SortCombo.IsVisible = true;
            OrdersBtn.IsVisible = true;
        }

        if (_user.Role == "Администратор")
        {
            AddProductBtn.IsVisible = true;
        }
        
        // Принудительное обновление привязок
        this.DataContext = this;
    }

    // Применение фильтров
    private void ApplyFilters()
    {
        var query = _context.Products.AsQueryable();

        // если непустое поле, то проверяем по полям
        if (!string.IsNullOrEmpty(SearchBox.Text))
        {
            var search = SearchBox.Text.ToLower();
            query = query.Where(p => 
                (p.Name != null && p.Name.ToLower().Contains(search)) ||
                (p.Category != null && p.Category.ToLower().Contains(search)) ||
                (p.Description != null && p.Description.ToLower().Contains(search)) ||
                (p.Manufacturer != null && p.Manufacturer.ToLower().Contains(search)) ||
                (p.Supplier != null && p.Supplier.ToLower().Contains(search)));
        }

        if (DiscountFilter.SelectedItem is ComboBoxItem discountItem && !string.IsNullOrEmpty(discountItem.Tag?.ToString()))
        {
            query = discountItem.Tag.ToString() switch
            {
                "0-11" => query.Where(p => p.Discount >= 0 && p.Discount <= 11),
                "12-18" => query.Where(p => p.Discount >= 12 && p.Discount <= 18),
                "19+" => query.Where(p => p.Discount >= 19),
                _ => query
            };
        }

        if (SortCombo.SelectedItem is ComboBoxItem sortItem)
        {
            query = sortItem.Tag?.ToString() switch
            {
                "price_asc" => query.OrderBy(p => p.Price),
                "price_desc" => query.OrderByDescending(p => p.Price),
                "stock_asc" => query.OrderBy(p => p.Stock),
                "stock_desc" => query.OrderByDescending(p => p.Stock),
                "discount_asc" => query.OrderBy(p => p.Discount),
                "discount_desc" => query.OrderByDescending(p => p.Discount),
                _ => query
            };
        }

        var filtered = query.ToList();
        foreach (var p in filtered)
        {
            if (!string.IsNullOrEmpty(p.Image) && !p.Image.StartsWith("avares://"))
                p.Image = $"avares://BikeApp/Assets/{p.Image}";
        }
        ProductsList.ItemsSource = filtered;
    }

    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e) => ApplyFilters();
    private void DiscountFilter_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();
    private void SortCombo_SelectionChanged(object? sender, SelectionChangedEventArgs e) => ApplyFilters();

    // Добавление товара при нажатии на кнопку Добавить товар
    private void AddProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (_editWindow != null) return;
        _editWindow = new AddEditProductWindow();
        _editWindow.Closed += (s, a) => { _editWindow = null; LoadProducts(); };
        _editWindow.ShowDialog(this);
    }

    // Редактирование товара при нажатии на кнопку Ред.
    private void EditProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (_editWindow != null) return;
        if (sender is Button btn && btn.Tag is int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                _editWindow = new AddEditProductWindow(product);
                _editWindow.Closed += (s, a) => { _editWindow = null; LoadProducts(); };
                _editWindow.ShowDialog(this);
            }
        }
    }

    // Редактирование товара при нажатии на кнопку Удал.
    private void DeleteProduct_Click(object? sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                // Загружаем все заказы и проверяем в памяти
                var orders = _context.Orders.ToList();
                bool inOrder = orders.Any(o => o.Article != null && 
                    o.Article.Split(',').Any(a => a.Trim() == product.Article));
                    
                if (inOrder)
                {
                    RoleText.Text = "Товар в заказе, удалить нельзя";
                    return;
                }

                _context.Products.Remove(product);
                _context.SaveChanges();
                LoadProducts();
            }
        }
    }

    // Переход на окно Заказа
    private void Orders_Click(object? sender, RoutedEventArgs e)
    {
        new OrdersWindow(_user).Show();
        Close();
    }

    // Выход с приложения
    private void Logout_Click(object? sender, RoutedEventArgs e)
    {
        new MainWindow().Show();
        Close();
    }
}