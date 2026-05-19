using System.ComponentModel.DataAnnotations.Schema;

namespace BikeApp;

[Table("pickup_point")]
public class PickupPoint
{
    [Column("id")]
    public int Id { get; set; }

    [Column("address")]
    public string Address { get; set; } = "";

    public override string ToString() => Address;
}