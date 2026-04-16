namespace FastPay.Infrastructure.Models;

public class Transaction
{
    public int Id { get; set; }
    public Guid Uuid { get; set; }
    public int SourceAccountId { get; set; }
    public int DestinationAccountId { get; set; }
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
}