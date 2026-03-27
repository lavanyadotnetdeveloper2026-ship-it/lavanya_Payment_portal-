using Microsoft.AspNetCore.Mvc;
using PaymentsPortal.API.Models;
using PaymentsPortal.API.Services;

namespace PaymentsPortal.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _service;

    public PaymentsController(IPaymentService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PaymentResponse>>> GetAll()
    {
        var payments = await _service.GetAllAsync();
        return Ok(payments);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentResponse>> GetById(int id)
    {
        var payment = await _service.GetByIdAsync(id);
        if (payment is null) return NotFound();
        return Ok(payment);
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> Create([FromBody] CreatePaymentRequest request)
    {
        try
        {
            var (payment, isNew) = await _service.CreateAsync(request);
            if (isNew)
                return CreatedAtAction(nameof(GetById), new { id = payment.Id }, payment);
            return Ok(payment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<PaymentResponse>> Update(int id, [FromBody] UpdatePaymentRequest request)
    {
        try
        {
            var payment = await _service.UpdateAsync(id, request);
            if (payment is null) return NotFound();
            return Ok(payment);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _service.DeleteAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
}
