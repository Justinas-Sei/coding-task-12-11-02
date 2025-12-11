using System;
using System.Threading.Tasks;
using AtlantisMarketplace.Domain.Models;
using AtlantisMarketplace.Domain.Repositories;

namespace AtlantisMarketplace.Domain.Services;

public class OrderService
{
    private OrderRepository _repository;
    private NotificationService _notificationService;
    private PaymentService _paymentService;

    public OrderService(OrderRepository repository, NotificationService notificationService, PaymentService paymentService)
    {
        _repository = repository;
        _notificationService = notificationService;
        _paymentService = paymentService;
    }

    public async Task CancelUnpaidOrders()
    {
        await _repository.CancelUnpaidOrders();
    }

    public async Task<bool> MarkOrderAsDelivered(string userId, Guid guid)
    {
        var result = await _repository.MarkDelivered(guid);

        if (result.Item1 == true) //If marking successful
        {
            _notificationService.SendNotification(result.Item2, null, "Order was successfully delivered");
        }

        return result.Item1;
    }

    public async Task<Order> GetOrder(Guid id)
    {
        return await _repository.GetOrder(id);
    }

    public async Task<string> CreateOrder(Order order)
    {
        try
        {
            order.Id = Guid.NewGuid();
            var payment = await _paymentService.CreatePayment(order.Id.ToString(), order.TotalPrice);
            // pasivaliduoti, uzsiloginti

            order.PaymentUrl = payment.PaymentUrl;
            order.PaymentId = payment.PaymentId;
            order.CreatedDate = DateTime.Now;
            order.State = "Created";

            await _repository.AddOrder(order);

            return order.PaymentUrl;
        }
        catch (Exception ex) 
        {
            // uzsiloginti
            return null;
        }
    }

    public async Task<bool> ConfirmOrder(string paymentId)
    {
        try
        {
            var order = await _repository.GetOrderByPaymentId(paymentId);
            
            var isSuccesfulConfirmation = await _paymentService.ValidatePayment(paymentId);

            order.State = "PAID";

            //var dbResponse = await _repository.Update(order);

            //if (dbResponse != null)
            //{
            //    // logai
            //    return false;
            //}

            return isSuccesfulConfirmation;
        }
        catch (Exception ex) 
        {
            // logai
            return false;
        }
    }
}