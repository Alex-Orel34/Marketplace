using PaymentService.Models;

namespace PaymentService.Services;

public interface IPaymentService
{
    Task<PaymentResponse> ProcessPaymentAsync(ProcessPaymentRequest request);
    Task<Payment?> GetPaymentByIdAsync(int id);
    Task<List<Payment>> GetUserPaymentsAsync(int userId);
    Task<Payment?> GetPaymentByOrderIdAsync(int orderId);
    Task<bool> RefundPaymentAsync(int paymentId);
}

