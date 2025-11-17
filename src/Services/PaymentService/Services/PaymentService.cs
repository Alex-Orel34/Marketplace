using PaymentService.Models;

namespace PaymentService.Services;

public class PaymentService : IPaymentService
{
    public Task<PaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request)
    {
        throw new NotImplementedException();
    }

    public Task<Payment?> GetPaymentByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Payment>> GetUserPaymentsAsync(int userId)
    {
        throw new NotImplementedException();
    }

    public Task<Payment?> GetPaymentByOrderIdAsync(int orderId)
    {
        throw new NotImplementedException();
    }

    public Task<bool> RefundPaymentAsync(int paymentId)
    {
        throw new NotImplementedException();
    }
}

