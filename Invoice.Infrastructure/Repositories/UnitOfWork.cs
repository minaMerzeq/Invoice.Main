using Invoice.Domain.Repositories;
using Invoice.Infrastructure.Persistence;

namespace Invoice.Infrastructure.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly InvoiceDbContext _context;
    public UnitOfWork(InvoiceDbContext context) => _context = context;
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => _context.SaveChangesAsync(ct);
}
