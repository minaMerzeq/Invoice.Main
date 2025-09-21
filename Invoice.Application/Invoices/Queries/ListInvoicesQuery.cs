using AutoMapper;
using Invoice.Application.DTOs;
using Invoice.Domain.Repositories;
using MediatR;

namespace Invoice.Application.Invoices.Queries;

public record ListInvoicesQuery() : IRequest<List<InvoiceDto>>;

public class ListInvoicesQueryHandler : IRequestHandler<ListInvoicesQuery, List<InvoiceDto>>
{
    private readonly IInvoiceRepository _repo;
    private readonly IMapper _mapper;
    public ListInvoicesQueryHandler(IInvoiceRepository repo, IMapper mapper)
    {
        _repo = repo; _mapper = mapper;
    }

    public async Task<List<InvoiceDto>> Handle(ListInvoicesQuery request, CancellationToken cancellationToken)
    {
        var list = await _repo.ListWithItemsAsync(cancellationToken);
        return _mapper.Map<List<InvoiceDto>>(list);
    }
}
