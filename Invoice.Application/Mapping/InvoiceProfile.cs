using AutoMapper;
using Invoice.Application.DTOs;
using DomainInvoice = Invoice.Domain.Entities.InvoiceObj;
using DomainInvoiceItem = Invoice.Domain.Entities.InvoiceItem;

namespace Invoice.Application.Mapping;

public class InvoiceProfile : Profile
{
    public InvoiceProfile()
    {
        CreateMap<DomainInvoiceItem, InvoiceItemDto>().ReverseMap();
        CreateMap<DomainInvoice, InvoiceDto>()
            .ForMember(d => d.Items, o => o.MapFrom(s => s.Items));
    }
}
