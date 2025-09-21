using System.Linq;
namespace Invoice.Domain.Entities;

public class InvoiceObj
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public DateTime InvoiceDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; private set; }

    public List<InvoiceItem> Items { get; set; } = new();

    public void RecalculateTotal()
    {
        TotalAmount = Items.Sum(i => i.LineTotal);
    }
}
