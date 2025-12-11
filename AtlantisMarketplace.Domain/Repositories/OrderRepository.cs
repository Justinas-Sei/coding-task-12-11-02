using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AtlantisMarketplace.Domain.DataModels;
using AtlantisMarketplace.Domain.Models;
using Microsoft.EntityFrameworkCore;

namespace AtlantisMarketplace.Domain.Repositories;

public class OrderRepository
{
    private AtlantisContext context;

    public OrderRepository(AtlantisContext context)
    {
        this.context = context;
    }

    public async Task<List<Order>> GetAllOrders(
        int offset,
        int limit)
    {
        return await context.Orders.Skip(offset).Take(limit).ToListAsync();
    }

    //Cancels orders that are not paid and older than 2 hours
    public async Task<int> CancelUnpaidOrders()
    {
        List<Order> orders;
        orders = await context.Orders.ToListAsync();

        int count = 0;
        //Searching for orders that are not paid, but older than 2 hours
        for (int i = 0; i < orders.Count(); i++)
        {
            if (orders[i].CreatedDate.AddMinutes(120) > DateTime.Now && orders[i].State != "PAID")
            {
                orders[i].State = "CANCELED";
                count += 1;
            }
        }
        if (count > 0)
        {
            await context.SaveChangesAsync();
        }

        return count;

    }

    public async Task<(bool, Order)> MarkDelivered(Guid guid)
    {
        var order = await context.Orders.FindAsync(guid);
        bool marked;
        if (order.State != "DELIVERED")
        {
            order.State = "DELIVERED";
            await context.SaveChangesAsync();
            marked = true;
        }
        else
        {
            marked = false;
        }

        return (marked, order);
    }

    public async Task<Order> GetOrder(Guid id)
    {
        return await context.Orders.FindAsync(id);
    }  
    
    public async Task<Order> GetOrderByPaymentId(string paymentId)
    {
        return await context.Orders.FirstOrDefaultAsync(p => p.PaymentId == paymentId);
    }

    public async Task<Order> AddOrder(Order order)
    {
        var addedOrder = context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        return addedOrder.Result.Entity;
    }
}