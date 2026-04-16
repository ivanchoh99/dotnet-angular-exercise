namespace FastPay.Infrastructure.Models;

using Microsoft.EntityFrameworkCore;


public class FastPayDbContext : DbContext
{
    public FastPayDbContext(DbContextOptions<FastPayDbContext> options) : base(options) { }
    public DbSet<Account> Accounts => Set<Account>();
    public DbSet<Transaction> Transactions => Set<Transaction>();
}