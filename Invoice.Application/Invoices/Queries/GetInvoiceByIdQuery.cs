using AutoMapper;
using Invoice.Application.DTOs;
using Invoice.Domain.Repositories;
using MediatR;

namespace Invoice.Application.Invoices.Queries;

public record GetInvoiceByIdQuery(int Id) : IRequest<InvoiceDto?>;

public class GetInvoiceByIdQueryHandler : IRequestHandler<GetInvoiceByIdQuery, InvoiceDto?>
{
    private readonly IInvoiceRepository _repo;
    private readonly IMapper _mapper;
    public GetInvoiceByIdQueryHandler(IInvoiceRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<InvoiceDto?> Handle(GetInvoiceByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _repo.GetWithItemsAsync(request.Id, cancellationToken);
        return entity is null ? null : _mapper.Map<InvoiceDto>(entity);
    }
}
