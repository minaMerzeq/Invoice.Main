using Invoice.Domain.Repositories;
using MediatR;

namespace Invoice.Application.Invoices.Commands;

public record DeleteInvoiceCommand(int Id) : IRequest<bool>;

public class DeleteInvoiceCommandHandler : IRequestHandler<DeleteInvoiceCommand, bool>
{
    private readonly IInvoiceRepository _repo;
    private readonly IUnitOfWork _uow;

    public DeleteInvoiceCommandHandler(IInvoiceRepository repo, IUnitOfWork uow)
    {
        _repo = repo; _uow = uow;
    }

    public async Task<bool> Handle(DeleteInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetWithItemsAsync(request.Id, cancellationToken);
        if (entity is null) return false;
        _repo.Remove(entity);
        await _uow.SaveChangesAsync(cancellationToken);
        return true;
    }
}
