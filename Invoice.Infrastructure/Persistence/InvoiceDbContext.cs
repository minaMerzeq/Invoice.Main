using Invoice.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Invoice.Infrastructure.Persistence;

public class InvoiceDbContext : DbContext
{
    public InvoiceDbContext(DbContextOptions<InvoiceDbContext> options) : base(options)
    {
    }

    public DbSet<InvoiceObj> Invoices => Set<InvoiceObj>();
    public DbSet<InvoiceItem> InvoiceItems => Set<InvoiceItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<InvoiceObj>(b =>
        {
            b.HasKey(i => i.Id);
            b.Property(i => i.CustomerName).IsRequired().HasMaxLength(200);
            b.Property(i => i.InvoiceDate).IsRequired();
            b.Property(i => i.TotalAmount).HasPrecision(18, 2);
            b.HasMany(i => i.Items)
             .WithOne()
             .HasForeignKey(ii => ii.InvoiceId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<InvoiceItem>(b =>
        {
            b.HasKey(ii => ii.Id);
            b.Property(ii => ii.Description).IsRequired().HasMaxLength(300);
            b.Property(ii => ii.Quantity).IsRequired();
            b.Property(ii => ii.UnitPrice).HasPrecision(18, 2);
        });
    }
}
