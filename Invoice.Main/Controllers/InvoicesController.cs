using MediatR;
using Microsoft.AspNetCore.Mvc;
using Invoice.Application.Invoices.Commands;
using Invoice.Application.Invoices.Queries;
using Invoice.Application.DTOs;

namespace Invoice.Main.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly IMediator _mediator;
    public InvoicesController(IMediator mediator) => _mediator = mediator;

    [HttpGet]
    public async Task<ActionResult<List<InvoiceDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new ListInvoicesQuery(), ct);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<InvoiceDto>> GetById(int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetInvoiceByIdQuery(id), ct);
        if (result is null) return NotFound();
        return Ok(result);
    }

    public class CreateInvoiceRequest
    {
        public string CustomerName { get; set; } = string.Empty;
        public DateTime InvoiceDate { get; set; }
        public List<InvoiceItemDto> Items { get; set; } = new();
    }

    [HttpPost]
    public async Task<ActionResult<InvoiceDto>> Create([FromBody] CreateInvoiceRequest request, CancellationToken ct)
    {
        if (request.Items.Count < 2)
        {
            ModelState.AddModelError("Items", "Invoice must contain at least two items.");
            return ValidationProblem(ModelState);
        }
        var created = await _mediator.Send(new CreateInvoiceCommand(request.CustomerName, request.InvoiceDate, request.Items), ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<InvoiceDto>> Update(int id, [FromBody] CreateInvoiceRequest request, CancellationToken ct)
    {
        var updated = await _mediator.Send(new UpdateInvoiceCommand(id, request.CustomerName, request.InvoiceDate, request.Items), ct);
        if (updated is null) return NotFound();
        return Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var ok = await _mediator.Send(new DeleteInvoiceCommand(id), ct);
        if (!ok) return NotFound();
        return NoContent();
    }
}
