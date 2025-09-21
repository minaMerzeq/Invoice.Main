using Invoice.Domain.Entities;
using Invoice.Domain.Repositories;
using Invoice.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Invoice.Infrastructure.Repositories;

public class InvoiceRepository : Repository<InvoiceObj>, IInvoiceRepository
{
    private readonly InvoiceDbContext _ctx;

    public InvoiceRepository(InvoiceDbContext context) : base(context)
    {
        _ctx = context;
    }

    public async Task<InvoiceObj?> GetWithItemsAsync(int id, CancellationToken ct = default)
    {
        return await _ctx.Invoices
            .Include(i => i.Items)
            .FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<List<InvoiceObj>> ListWithItemsAsync(CancellationToken ct = default)
    {
        return await _ctx.Invoices.Include(i => i.Items).AsNoTracking().ToListAsync(ct);
    }
}
