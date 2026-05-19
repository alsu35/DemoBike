using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BikeApp;

[Table("account")]
public class Account
{
    [Key]
    [Column("id_account")]
    public int IdAccount { get; set; }

    [Column("full_name")]
    public string FullName { get; set; } = "";

    [Column("email")]
    public string Email { get; set; } = "";

    [Column("password")]
    public string Password { get; set; } = "";

    [Column("role")]
    public string Role { get; set; } = "Авторизированный клиент";

    public override string ToString() => FullName;
}