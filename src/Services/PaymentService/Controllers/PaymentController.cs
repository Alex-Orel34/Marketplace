using Microsoft.AspNetCore.Mvc;
using PaymentService.Models;
using PaymentService.Services;

namespace PaymentService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("process")]
    public async Task<IActionResult> ProcessPayment([FromBody] ProcessPaymentRequest request)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetPaymentById(int id)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpGet("user/{userId}")]
    public async Task<IActionResult> GetUserPayments(int userId)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpGet("order/{orderId}")]
    public async Task<IActionResult> GetPaymentByOrderId(int orderId)
    {
        // TODO: Implement
        return Ok();
    }

    [HttpPost("{paymentId}/refund")]
    public async Task<IActionResult> RefundPayment(int paymentId)
    {
        // TODO: Implement
        return Ok();
    }
}

