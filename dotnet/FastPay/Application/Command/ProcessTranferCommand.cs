using MediatR;

public record ProcessTranferCommand(int SourceAccountId, int DestinationAccountId, uint Amount) : IRequest<IResult>;