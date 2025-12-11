using System.Threading.Tasks;
using AtlantisMarketplace.Domain.DTO;
using AtlantisMarketplace.Domain.ExternalServices;

namespace AtlantisMarketplace.Domain.Services;

public class PaymentService
{
    private const string PaymentHost = "https://fakepay.com/payment";
    private readonly FakePayService _fakePayService;

    public PaymentService(FakePayService fakePayService)
    {
        _fakePayService = fakePayService;
    }

    public async Task<PaymentDTO> CreatePayment(string orderId, float amount)
    {
        var paymentId = await _fakePayService.CreatePayment(orderId, amount);

        return new PaymentDTO
        {
            PaymentId = paymentId,
            PaymentUrl = PaymentHost + "/" + paymentId
        };
    }

    public async Task<bool> ValidatePayment(string paymentId)
    {
        var isPaid = await _fakePayService.ValidatePayment(paymentId);

        return isPaid;
    }
}