using AutoMapper;
using Invoice.Application.DTOs;
using Invoice.Domain.Entities;
using Invoice.Domain.Repositories;
using MediatR;

namespace Invoice.Application.Invoices.Commands;

public record CreateInvoiceCommand(string CustomerName, DateTime InvoiceDate, List<InvoiceItemDto> Items) : IRequest<InvoiceDto>;

public class CreateInvoiceCommandHandler : IRequestHandler<CreateInvoiceCommand, InvoiceDto>
{
    private readonly IInvoiceRepository _repo;
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public CreateInvoiceCommandHandler(IInvoiceRepository repo, IUnitOfWork uow, IMapper mapper)
    {
        _repo = repo; _uow = uow; _mapper = mapper;
    }

    public async Task<InvoiceDto> Handle(CreateInvoiceCommand request, CancellationToken cancellationToken)
    {
        var entity = new Invoice.Domain.Entities.InvoiceObj
        {
            CustomerName = request.CustomerName,
            InvoiceDate = request.InvoiceDate,
            Items = request.Items.Select(i => new InvoiceItem
            {
                Description = i.Description,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice
            }).ToList()
        };
        entity.RecalculateTotal();
        await _repo.AddAsync(entity, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        var created = await _repo.GetWithItemsAsync(entity.Id, cancellationToken) ?? entity;
        return _mapper.Map<InvoiceDto>(created);
    }
}
