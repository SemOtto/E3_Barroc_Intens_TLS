using BarrocIntensTLS.Models;

namespace BarrocIntensTLS.Data
{
    internal class DatabaseSeeder
    {
        public static void Seed(AppDbContext db)
        {
            string[] departments =
            {
                "Sales",
                "Inkoop",
                "Finance",
                "Maintenance"
            };

            foreach (var name in departments)
            {
                if (!db.Departments.Any(d => d.Name == name))
                {
                    db.Departments.Add(new Department
                    {
                        Name = name
                    });
                }
            }

            db.SaveChanges();

            var password = Environment.GetEnvironmentVariable(
                "BARROC_TEST_PASSWORD");

            if (!string.IsNullOrEmpty(password))
            {
                foreach (var name in departments)
                {
                    var department = db.Departments.First(d => d.Name == name);
                    var email = $"{name.ToLowerInvariant()}@barroc.test";

                    if (!db.Employees.Any(e => e.Email == email))
                    {
                        db.Employees.Add(new Employee
                        {
                            DepartmentId = department.Id,
                            Name = $"Testmedewerker {name}",
                            Email = email,
                            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                            Role = name,
                            IsActive = true
                        });
                    }
                }

                db.SaveChanges();
            }

            db.SaveChanges();

            if (!db.Customers.Any())
            {
                db.Customers.AddRange(
                    new Customer
                    {
                        Name = "Bakkerij De Korst",
                        Address = "Markt 12",
                        PostalCode = "4611 AB",
                        City = "Bergen op Zoom",
                        Email = "bakkerij@example.com",
                        PaymentMethod = "Factuur",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Customer
                    {
                        Name = "Kantoor De Brug",
                        Address = "Stationsstraat 24",
                        PostalCode = "4701 AB",
                        City = "Roosendaal",
                        Email = "kantoor@example.com",
                        PaymentMethod = "Factuur",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    },
                    new Customer
                    {
                        Name = "Hotel De Haven",
                        Address = "Havenstraat 8",
                        PostalCode = "4811 AB",
                        City = "Breda",
                        Email = "hotel@example.com",
                        PaymentMethod = "Factuur",
                        IsActive = true,
                        CreatedAt = DateTime.Now
                    }
                );

                db.SaveChanges();
            }

            if (!db.Products.Any())
            {
                db.Products.AddRange(
                    new Product
                    {
                        Name = "Barroc Basic",
                        Type = "Koffiemachine",
                        Price = 1250.00m,
                        StockQuantity = 10,
                        IsAvailable = true
                    },
                    new Product
                    {
                        Name = "Barroc Premium",
                        Type = "Koffiemachine",
                        Price = 2450.00m,
                        StockQuantity = 5,
                        IsAvailable = true
                    },
                    new Product
                    {
                        Name = "Arabica koffiebonen 1kg",
                        Type = "Koffiebonen",
                        Price = 19.95m,
                        StockQuantity = 100,
                        IsAvailable = true
                    },
                    new Product
                    {
                        Name = "Robusta koffiebonen 1kg",
                        Type = "Koffiebonen",
                        Price = 15.95m,
                        StockQuantity = 80,
                        IsAvailable = true
                    },
                    new Product
                    {
                        Name = "Waterfilter",
                        Type = "Onderdeel",
                        Price = 24.95m,
                        StockQuantity = 30,
                        IsAvailable = true
                    },
                    new Product
                    {
                        Name = "Waterpomp",
                        Type = "Onderdeel",
                        Price = 89.95m,
                        StockQuantity = 15,
                        IsAvailable = true
                    }
                );

                db.SaveChanges();
            }
        }
    }
}