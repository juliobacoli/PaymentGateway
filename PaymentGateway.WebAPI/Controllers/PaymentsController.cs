using Microsoft.AspNetCore.Mvc;
using PaymentGateway.Application.DTOs;
using PaymentGateway.Application.UseCases;

namespace PaymentGateway.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly CreatePaymentUseCase _createPaymentUseCase;
    private readonly GetPaymentStatusUseCase _getPaymentStatusUseCase;

    public PaymentsController(CreatePaymentUseCase createPaymentUseCase, GetPaymentStatusUseCase getPaymentStatusUseCase)
    {
        _createPaymentUseCase = createPaymentUseCase;
        _getPaymentStatusUseCase = getPaymentStatusUseCase;
    }

    [HttpPost]
    public async Task<ActionResult<PaymentResponse>> CreatePayment([FromBody] CreatePaymentRequest request)
    {
        try
        {
            var response = await _createPaymentUseCase.ExecuteAsync(request);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PaymentResponse>> GetPaymentStatus(string id)
    {
        try
        {
            var response = await _getPaymentStatusUseCase.ExecuteAsync(id);
            return Ok(response);
        }
        catch (Exception ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }
}
