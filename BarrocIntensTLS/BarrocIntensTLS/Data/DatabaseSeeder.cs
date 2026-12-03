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

            var customer = db.Customers.FirstOrDefault(c =>
                c.Email == "bakkerij@example.com");

            var employee = db.Employees.FirstOrDefault(e =>
                e.Email == "sales@barroc.test");

            var machine = db.Products.FirstOrDefault(p =>
                p.Name == "Barroc Basic");

            var beans = db.Products.FirstOrDefault(p =>
                p.Name == "Arabica koffiebonen 1kg");

            if (customer == null || employee == null ||
                machine == null || beans == null)
                return;

            var quote = db.Quotes.FirstOrDefault(q =>
                q.CustomerId == customer.Id &&
                q.Notes == "Offerte voor koffiemachine en koffiebonen");

            if (quote == null)
            {
                quote = new Quote
                {
                    CustomerId = customer.Id,
                    EmployeeId = employee.Id,
                    QuoteDate = DateOnly.FromDateTime(DateTime.Today),
                    Status = "Goedgekeurd",
                    PaymentPeriod = 30,
                    TotalAmount = 1289.90m,
                    Notes = "Offerte voor koffiemachine en koffiebonen"
                };

                db.Quotes.Add(quote);
                db.SaveChanges();
            }

            if (!db.QuoteItems.Any(q => q.QuoteId == quote.Id))
            {
                db.QuoteItems.AddRange(
                    new QuoteItem
                    {
                        QuoteId = quote.Id,
                        ProductId = machine.Id,
                        Quantity = 1,
                        UnitPrice = machine.Price
                    },
                    new QuoteItem
                    {
                        QuoteId = quote.Id,
                        ProductId = beans.Id,
                        Quantity = 2,
                        UnitPrice = beans.Price
                    }
                );

                db.SaveChanges();
            }

            var contract = db.Contracts.FirstOrDefault(c =>
                c.QuoteId == quote.Id);

            if (contract == null)
            {
                contract = new Contract
                {
                    QuoteId = quote.Id,
                    CustomerId = customer.Id,
                    StartDate = DateOnly.FromDateTime(DateTime.Today),
                    EndDate = DateOnly.FromDateTime(DateTime.Today.AddYears(1)),
                    PaymentPeriod = 30,
                    Status = "Actief",
                    SignedAt = DateTime.Now
                };

                db.Contracts.Add(contract);
                db.SaveChanges();
            }

            if (!db.ContractItems.Any(c => c.ContractId == contract.Id))
            {
                db.ContractItems.AddRange(
                    new ContractItem
                    {
                        ContractId = contract.Id,
                        ProductId = machine.Id,
                        Quantity = 1,
                        UnitPrice = machine.Price
                    },
                    new ContractItem
                    {
                        ContractId = contract.Id,
                        ProductId = beans.Id,
                        Quantity = 2,
                        UnitPrice = beans.Price
                    }
                );

                db.SaveChanges();
            }

            var coffeeMachine = db.Machines.FirstOrDefault(m =>
                m.SerialNumber == "BR-2026-001");

            if (coffeeMachine == null)
            {
                coffeeMachine = new Machine
                {
                    ProductId = machine.Id,
                    ContractId = contract.Id,
                    SerialNumber = "BR-2026-001",
                    Status = "Actief"
                };

                db.Machines.Add(coffeeMachine);
                db.SaveChanges();
            }

            var mechanic = db.Employees.FirstOrDefault(e =>
                e.Email == "maintenance@barroc.test");

            if (mechanic == null)
                return;

            var appointment = db.MaintenanceAppointments.FirstOrDefault(a =>
                a.MachineId == coffeeMachine.Id &&
                a.Notes == "Periodiek onderhoud");

            if (appointment == null)
            {
                appointment = new MaintenanceAppointment
                {
                    MachineId = coffeeMachine.Id,
                    EmployeeId = mechanic.Id,
                    ScheduledDate = DateTime.Today.AddDays(7),
                    Status = "Gepland",
                    Notes = "Periodiek onderhoud"
                };

                db.MaintenanceAppointments.Add(appointment);
                db.SaveChanges();
            }

            if (!db.WorkOrders.Any(w =>
                w.AppointmentId == appointment.Id))
            {
                db.WorkOrders.Add(new WorkOrder
                {
                    AppointmentId = appointment.Id,
                    MachineId = coffeeMachine.Id,
                    EmployeeId = mechanic.Id,
                    Description = "Koffiemachine reinigen en waterfilter controleren",
                    Status = "Open",
                    CreatedAt = DateTime.Now
                });

                db.SaveChanges();
            }
        }
    }
}