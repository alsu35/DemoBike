using Avalonia.Controls;
using Avalonia.Interactivity;
using dbApp;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;

namespace BikeApp;

public partial class AddEditOrderWindow : Window
{
    private readonly AppDbContext _context;
    private readonly Order? _order;

    public AddEditOrderWindow(Order? order = null)
    {
        InitializeComponent();
        _context = new AppDbContext();
        _order = order;

        LoadPickupPoints();
        LoadClients();

        if (_order != null)
        {
            TitleText.Text = "Редактирование заказа";
            OrderNumberTextBox.Text = _order.OrderNumber?.ToString();
            ArticleTextBox.Text = _order.Article;
            
            foreach (var obj in StatusComboBox.Items)
            {
                if (obj is ComboBoxItem item && item.Content?.ToString() == _order.Status)
                {
                    StatusComboBox.SelectedItem = item;
                    break;
                }
            }
            // Поиск пункта выдачи по id в PickupPoints
            if (_order.PickupPointId.HasValue)
            {
                var point = _context.PickupPoints.Find(_order.PickupPointId.Value);
                if (point != null) PickupPointComboBox.SelectedItem = point;
            }

            // Поиск клиента по id в Accounts
            if (_order.ClientId.HasValue)
            {
                var client = _context.Accounts.Find(_order.ClientId.Value);
                if (client != null) ClientComboBox.SelectedItem = client;
            }
            
            OrderDateTextBox.Text = _order.OrderDate?.ToString("yyyy-MM-dd");
            DeliveryDateTextBox.Text = _order.DeliveryDate?.ToString("yyyy-MM-dd");
        }
        else
        {
            TitleText.Text = "Добавление заказа";
        }
    }

    // Вывод списка пунктов выдачи
    private void LoadPickupPoints()
    {
        PickupPointComboBox.ItemsSource = _context.PickupPoints.ToList();
    }

    // Вывод списка клиентов
    private void LoadClients()
    {
        ClientComboBox.ItemsSource = _context.Accounts
            .Where(a => a.Role == "Авторизированный клиент")
            .ToList();
    }

    // Сохранение формы заказов
    private void Save_Click(object? sender, RoutedEventArgs e)
    {
        Order order;
        
        if (_order != null)
        {
            order = _context.Orders
                .Include(o => o.PickupPoint)
                .Include(o => o.Client)
                .FirstOrDefault(o => o.Id == _order.Id);
            if (order == null) return;
        }
        else
        {
            order = new Order();
            _context.Orders.Add(order);
        }
        
        order.OrderNumber = int.TryParse(OrderNumberTextBox.Text, out var num) ? num : 1;
        order.Article = ArticleTextBox.Text;
        order.Status = (StatusComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString();
        
        if (PickupPointComboBox.SelectedItem is PickupPoint point)
            order.PickupPointId = point.Id;
        
        if (ClientComboBox.SelectedItem is Account client)
            order.ClientId = client.IdAccount;
        
        if (DateTime.TryParse(OrderDateTextBox.Text, out var orderDate))
            order.OrderDate = DateTime.SpecifyKind(orderDate, DateTimeKind.Utc);
        else
            order.OrderDate = null;
        
        if (DateTime.TryParse(DeliveryDateTextBox.Text, out var deliveryDate))
            order.DeliveryDate = DateTime.SpecifyKind(deliveryDate, DateTimeKind.Utc);
        else
            order.DeliveryDate = null;

        _context.SaveChanges();
        Close();
    }
    // Отмена и закрытие формы
    private void Cancel_Click(object? sender, RoutedEventArgs e)
    {
        Close();
    }
}