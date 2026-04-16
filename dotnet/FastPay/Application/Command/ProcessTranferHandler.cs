namespace FastPay.Application.Command;

using FastPay.Infrastructure.Models;
using MediatR;
using Microsoft.EntityFrameworkCore;

public class ProcessTranferHandler(FastPayDbContext dbContext) : IRequestHandler<ProcessTranferCommand, IResult>
{
    public async Task<IResult> Handle(ProcessTranferCommand request, CancellationToken ct)
    {
        using var transaction = await dbContext.Database.BeginTransactionAsync(ct);
        try
        {

            if (request.Amount <= 0)
            {
                return Results.Problem("Monto de la transacción invalido");
            }

            var source = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == request.SourceAccountId);
            var destination = await dbContext.Accounts.FirstOrDefaultAsync(a => a.Id == request.DestinationAccountId);

            if (source == null || destination == null) return Results.Problem("Cuentas no encontradas");
            if (source.Balance < request.Amount) return Results.Problem("Fondos insuficientes");

            source.Balance -= request.Amount;
            destination.Balance += request.Amount;

            var newTransaction = new Transaction
            {
                Uuid = Guid.NewGuid(),
                SourceAccountId = request.SourceAccountId,
                DestinationAccountId = request.DestinationAccountId,
                Amount = request.Amount,
                Date = DateTime.UtcNow,
            };

            dbContext.Transactions.Add(newTransaction);
            await dbContext.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);

            return Results.Ok(new { TransactionId = newTransaction.Uuid, Status = "Success" });
        }
        catch (Exception e)
        {
            await transaction.RollbackAsync(ct);
            Console.WriteLine(e);
            return Results.Problem("Error interno al procesar el pago, intente nuevamente");
        }
    }
}