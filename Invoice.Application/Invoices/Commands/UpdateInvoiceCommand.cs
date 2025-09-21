using AutoMapper;
using Invoice.Application.DTOs;
using Invoice.Domain.Entities;
using Invoice.Domain.Repositories;
using MediatR;

namespace Invoice.Application.Invoices.Commands;

public record UpdateInvoiceCommand(int Id, string CustomerName, DateTime InvoiceDate, List<InvoiceItemDto> Items) : IRequest<InvoiceDto?>;

public class UpdateInvoiceCommandHandler : IRequestHandler<UpdateInvoiceCommand, InvoiceDto?>
{
    private readonly IInvoiceRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UpdateInvoiceCommandHandler(IInvoiceRepository repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo; _uow = uow; _mapper = mapper;
    }

    public async Task<InvoiceDto?> Handle(UpdateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetWithItemsAsync(request.Id, cancellationToken);
        if (entity is null) return null;

        entity.CustomerName = request.CustomerName;
        entity.InvoiceDate = request.InvoiceDate;
        // replace items (simple approach)
        entity.Items.Clear();
        foreach (var item in request.Items)
        {
            entity.Items.Add(new InvoiceItem
            {
                Description = item.Description,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice
            });
        }
        entity.RecalculateTotal();

        _repo.Update(entity);
        await _uow.SaveChangesAsync(cancellationToken);

        var updated = await _repo.GetWithItemsAsync(entity.Id, cancellationToken) ?? entity;
        return _mapper.Map<InvoiceDto>(updated);
    }
}
