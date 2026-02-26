using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using OrderManagementApp.Domain.Entities;
using OrderManagementApp.Infrastructure.Data;

namespace OrderManagementApp.Infrastructure.Services
{
    public class CustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService()
        {
            _context = new ApplicationDbContext();
        }

        public async Task AddCustomerAsync(string name, string email, string phone)
        {
            try
            {
                var customer = new Customer
                {
                    FullName = name,
                    Email = email,
                    PhoneNumber = phone
                };

                _context.Customers.Add(customer);
                await _context.SaveChangesAsync();

                Console.WriteLine("Customer added successfully.");
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Error adding customer: " + ex.Message);
            }
        }

        public async Task<List<Customer>> GetAllCustomersAsync()
        {
            return await _context.Customers.ToListAsync();
        }
    }
}