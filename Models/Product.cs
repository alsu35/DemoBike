using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeApp;

[Table("product")]
public class Product
{
    [Column("id")]
    public int Id { get; set; }

    [Column("article")]
    public string Article { get; set; } = "";

    [Column("name")]
    public string Name { get; set; } = "";

    [Column("unit")]
    public string Unit { get; set; } = "шт.";

    [Column("price")]
    public decimal Price { get; set; }

    [Column("supplier")]
    public string? Supplier { get; set; }

    [Column("manufacturer")]
    public string? Manufacturer { get; set; }

    [Column("category")]
    public string? Category { get; set; }

    [Column("discount")]
    public int? Discount { get; set; }

    [Column("stock")]
    public int? Stock { get; set; }

    [Column("description")]
    public string? Description { get; set; }

    [Column("image")]
    public string? Image { get; set; }
}