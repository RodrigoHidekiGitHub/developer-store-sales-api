using DeveloperStore.Application.Sales.DTOs;
using DeveloperStore.Application.Sales.Services;
using DeveloperStore.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace DeveloperStore.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class SalesController : ControllerBase
{
    private readonly ISaleService _service;

    public SalesController(ISaleService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyCollection<SaleResponse>>> GetAll(CancellationToken cancellationToken)
    {
        var sales = await _service.GetAllAsync(cancellationToken);
        return Ok(sales);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<SaleResponse>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var sale = await _service.GetByIdAsync(id, cancellationToken);
        return sale is null ? NotFound() : Ok(sale);
    }

    [HttpPost]
    public async Task<ActionResult<SaleResponse>> Create(CreateSaleRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var sale = await _service.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, sale);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<SaleResponse>> Update(Guid id, UpdateSaleRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var sale = await _service.UpdateAsync(id, request, cancellationToken);
            return sale is null ? NotFound() : Ok(sale);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _service.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPatch("{id:guid}/cancel")]
    public async Task<ActionResult<SaleResponse>> Cancel(Guid id, CancellationToken cancellationToken)
    {
        var sale = await _service.CancelAsync(id, cancellationToken);
        return sale is null ? NotFound() : Ok(sale);
    }

    [HttpPatch("{saleId:guid}/items/{itemId:guid}/cancel")]
    public async Task<ActionResult<SaleResponse>> CancelItem(Guid saleId, Guid itemId, CancellationToken cancellationToken)
    {
        try
        {
            var sale = await _service.CancelItemAsync(saleId, itemId, cancellationToken);
            return sale is null ? NotFound() : Ok(sale);
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
