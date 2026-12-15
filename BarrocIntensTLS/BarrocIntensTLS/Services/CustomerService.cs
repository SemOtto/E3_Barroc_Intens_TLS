using BarrocIntensTLS.Data;
using BarrocIntensTLS.Models;
using Microsoft.EntityFrameworkCore;

namespace BarrocIntensTLS.Services;

internal class CustomerService
{
    public async Task<List<Customer>> GetCustomersAsync()
    {
        using var db = new AppDbContext();

        return await db.Customers.AsNoTracking()
            .OrderBy(customer => customer.Name)
            .ThenBy(customer => customer.Id)
            .ToListAsync();
    }

    public async Task AddCustomerAsync(Customer customer)
    {
        var errors = CustomerValidator.Validate(customer);

        if (errors.Count > 0)
        {
            throw new ArgumentException(string.Join("\n", errors));
        }

        customer.IsActive = true;
        customer.CreatedAt = DateTime.Now;

        using var db = new AppDbContext();

        db.Customers.Add(customer);
        await db.SaveChangesAsync();
    }
}
