namespace FastPay.Infrastructure.Models;

public class Account
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public string Number { get; set; }
    public decimal Balance { get; set; }
}