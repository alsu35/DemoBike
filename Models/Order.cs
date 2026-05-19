using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeApp;

[Table("order")]
public class Order
{
    [Column("id")]
    public int Id { get; set; }

    [Column("order_number")]
    public int? OrderNumber { get; set; }

    [Column("article")]
    public string? Article { get; set; }

    [Column("order_date")]
    public DateTime? OrderDate { get; set; }

    [Column("delivery_date")]
    public DateTime? DeliveryDate { get; set; }

    [Column("pickup_point_id")]
    public int? PickupPointId { get; set; }

    [Column("client_id")]
    public int? ClientId { get; set; }

    [Column("pickup_code")]
    public string? PickupCode { get; set; }

    [Column("status")]
    public string? Status { get; set; }

    // Навигационные свойства
    [ForeignKey("PickupPointId")]
    public PickupPoint? PickupPoint { get; set; }

    [ForeignKey("ClientId")]
    public Account? Client { get; set; }

    // Вычисляемые свойства для отображения
    public string OrderDateString => OrderDate?.ToString("dd.MM.yyyy") ?? "";
    public string DeliveryDateString => DeliveryDate?.ToString("dd.MM.yyyy") ?? "";
    
    // Отображение ФИО клиента
    public string ClientName => Client?.FullName ?? "";
}