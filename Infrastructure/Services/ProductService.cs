using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Domain.Entities;
using OrderManagementApp.Infrastructure.Data;

namespace OrderManagementApp.Infrastructure.Services
{
    public class ProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService()
        {
            _context = new ApplicationDbContext();
        }

        public async Task AddProductAsync(string name, decimal price, int stock)
        {
            try
            {
                var product = new Product
                {
                    Name = name,
                    Price = price,
                    Stock = stock
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                Console.WriteLine("Product added successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error adding product: " + ex.Message);
            }
        }

        public async Task<List<Product>> GetAllProductsAsync()
{
    return await _context.Products
        .AsNoTracking()
        .ToListAsync();
}
    }
}