using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Domain.Entities;
using OrderManagementApp.Infrastructure.Data;

namespace OrderManagementApp.Infrastructure.Services
{
    public class OrderService
    {
        private readonly ApplicationDbContext _context;

        public OrderService()
        {
            _context = new ApplicationDbContext();
        }

        public async Task CreateOrderAsync(int customerId, List<(int productId, int quantity)> items)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                var customer = await _context.Customers.FindAsync(customerId);
                if (customer == null)
                {
                    Console.WriteLine("Customer not found.");
                    return;
                }

                var order = new Order
                {
                    CustomerId = customerId,
                    OrderDate = DateTime.Now,
                    Status = "Pending"
                };

                _context.Orders.Add(order);
                await _context.SaveChangesAsync();

                decimal totalAmount = 0;

                foreach (var item in items)
                {
                    var product = await _context.Products.FindAsync(item.productId);

                    if (product == null)
                    {
                        Console.WriteLine($"Product {item.productId} not found.");
                        return;
                    }

                    if (product.Stock < item.quantity)
                    {
                        Console.WriteLine($"Not enough stock for {product.Name}");
                        return;
                    }

                    product.Stock -= item.quantity;

                    var orderItem = new OrderItem
                    {
                        OrderId = order.OrderId,
                        ProductId = product.ProductId,
                        Quantity = item.quantity,
                        UnitPrice = product.Price,
                        SubTotal = product.Price * item.quantity
                    };

                    totalAmount += orderItem.SubTotal;

                    _context.OrderItems.Add(orderItem);
                }

                order.TotalAmount = totalAmount;

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                Console.WriteLine("Order created successfully.");
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine("Error creating order: " + ex.Message);
            }
        }
    }
}