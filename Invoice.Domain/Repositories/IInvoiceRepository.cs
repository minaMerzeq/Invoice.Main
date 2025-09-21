using Invoice.Domain.Entities;

namespace Invoice.Domain.Repositories;

public interface IInvoiceRepository : IRepository<InvoiceObj>
{
    Task<InvoiceObj?> GetWithItemsAsync(int id, CancellationToken ct = default);
    Task<List<InvoiceObj>> ListWithItemsAsync(CancellationToken ct = default);
}
