using BarrocIntensTLS.Models;

namespace BarrocIntensTLS.Data
{
    internal class DatabaseSeeder
    {
        public static void Seed(AppDbContext db)
        {
            NormalizeValues(db);
            SeedEmployees(db);
            SeedCustomers(db);
            SeedProducts(db);
            SeedContracts(db);
            SeedOtherData(db);
        }

        private static void SeedEmployees(AppDbContext db)
        {
            string[] departments = { "Sales", "Inkoop", "Finance", "Maintenance" };
            string password = "BarrocTest123!";

            foreach (string name in departments)
            {
                if (!db.Departments.Any(d => d.Name == name))
                    db.Departments.Add(new Department { Name = name });
            }

            db.SaveChanges();

            foreach (string name in departments)
            {
                string email = $"{name.ToLower()}@barroc.test";
                var department = db.Departments.First(d => d.Name == name);

                if (!db.Employees.Any(e => e.Email == email))
                {
                    db.Employees.Add(new Employee
                    {
                        Name = $"Testmedewerker {name}",
                        Email = email,
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                        DepartmentId = department.Id,
                        Role = name,
                        IsActive = true
                    });
                }
            }

            db.SaveChanges();
        }

        private static void SeedCustomers(AppDbContext db)
        {
            Customer[] customers =
            {
                new Customer { Name = "Bakkerij De Korst", Email = "bakkerij@example.com", Address = "Markt 12", PostalCode = "4611 AB", City = "Bergen op Zoom" },
                new Customer { Name = "Kantoor De Brug", Email = "kantoor@example.com", Address = "Stationsstraat 24", PostalCode = "4701 AB", City = "Roosendaal" },
                new Customer { Name = "Hotel De Haven", Email = "hotel@example.com", Address = "Havenstraat 8", PostalCode = "4811 AB", City = "Breda" },
                new Customer { Name = "De Vries Accountancy", Email = "dashboard.demo01@example.com", City = "Bergen op Zoom" },
                new Customer { Name = "Van Dijk Architecten", Email = "dashboard.demo02@example.com", City = "Roosendaal" },
                new Customer { Name = "Hotel De Linde", Email = "dashboard.demo03@example.com", City = "Breda" },
                new Customer { Name = "Bakkerij West", Email = "dashboard.demo04@example.com", City = "Bergen op Zoom" },
                new Customer { Name = "Kantoor De Markt", Email = "dashboard.demo05@example.com", City = "Tilburg" },
                new Customer { Name = "Studio Noord", Email = "dashboard.demo06@example.com", City = "Rotterdam" },
                new Customer { Name = "Lunchroom De Hoek", Email = "dashboard.demo07@example.com", City = "Breda" }
            };

            foreach (var customer in customers)
            {
                if (!db.Customers.Any(c => c.Email == customer.Email))
                {
                    customer.IsActive = true;
                    customer.PaymentMethod = "Invoice";
                    customer.CreatedAt = DateTime.Today;
                    db.Customers.Add(customer);
                }
            }

            db.SaveChanges();
        }

        private static void SeedProducts(AppDbContext db)
        {
            Product[] products =
            {
                new Product { Name = "Barroc Basic", Type = "Machine", Price = 1250, StockQuantity = 10 },
                new Product { Name = "Barroc Premium", Type = "Machine", Price = 2450, StockQuantity = 5 },
                new Product { Name = "Barroc Espresso 100", Type = "Machine", Price = 1850, StockQuantity = 8 },
                new Product { Name = "Barroc Compact", Type = "Machine", Price = 990, StockQuantity = 6 },
                new Product { Name = "Arabica koffiebonen 1kg", Type = "CoffeeBeans", Price = 19.95m, StockQuantity = 100 },
                new Product { Name = "Robusta koffiebonen 1kg", Type = "CoffeeBeans", Price = 15.95m, StockQuantity = 80 },
                new Product { Name = "Waterfilter", Type = "Part", Price = 24.95m, StockQuantity = 30 },
                new Product { Name = "Waterpomp", Type = "Part", Price = 89.95m, StockQuantity = 15 },
                new Product { Name = "Zetgroep", Type = "Part", Price = 125, StockQuantity = 2 },
                new Product { Name = "Stoomventiel", Type = "Part", Price = 35, StockQuantity = 3 },
                new Product { Name = "Afdichtring", Type = "Part", Price = 5, StockQuantity = 4 }
            };

            foreach (var product in products)
            {
                if (!db.Products.Any(p => p.Name == product.Name))
                {
                    product.IsAvailable = true;
                    db.Products.Add(product);
                }
            }

            db.SaveChanges();
        }

        private static void SeedContracts(AppDbContext db)
        {
            DateTime today = DateTime.Today;
            DateOnly date = DateOnly.FromDateTime(today);

            var sales = db.Employees.First(e => e.Email == "sales@barroc.test");
            var mechanic = db.Employees.First(e => e.Email == "maintenance@barroc.test");
            var beans = db.Products.First(p => p.Name == "Arabica koffiebonen 1kg");

            string[] emails =
            {
                "bakkerij@example.com",
                "dashboard.demo01@example.com",
                "dashboard.demo02@example.com",
                "dashboard.demo03@example.com",
                "dashboard.demo04@example.com",
                "dashboard.demo05@example.com"
            };

            string[] machineNames =
            {
                "Barroc Basic",
                "Barroc Espresso 100",
                "Barroc Premium",
                "Barroc Compact",
                "Barroc Basic",
                "Barroc Espresso 100"
            };

            string[] notes =
            {
                "Periodiek onderhoud",
                "Periodiek onderhoud",
                "Zetgroep controleren",
                "Filter vervangen",
                "Waterpomp controleren",
                "Machine reinigen"
            };

            decimal[] amounts = { 1289.90m, 250, 375, 500, 625, 750 };
            int[] dueDays = { 30, -14, -5, 15, 25, -2 };

            DateTime[] appointments =
            {
                today.AddDays(7),
                today.AddHours(9),
                today.AddHours(11),
                today.AddHours(14),
                today.AddDays(1).AddHours(10),
                today.AddDays(2).AddHours(10)
            };

            for (int i = 0; i < emails.Length; i++)
            {
                var customer = db.Customers.First(c => c.Email == emails[i]);
                var product = db.Products.First(p => p.Name == machineNames[i]);

                string quoteNotes = i == 0
                    ? "Offerte voor koffiemachine en koffiebonen"
                    : $"DASH-DEMO-{i:D2}";

                var quote = db.Quotes.FirstOrDefault(q => q.CustomerId == customer.Id && q.Notes == quoteNotes);

                if (quote == null)
                {
                    quote = new Quote
                    {
                        CustomerId = customer.Id,
                        EmployeeId = sales.Id,
                        QuoteDate = i == 0 ? date : date.AddDays(-40),
                        Status = "Approved",
                        PaymentPeriod = 30,
                        TotalAmount = i == 0 ? 1289.90m : product.Price,
                        Notes = quoteNotes
                    };

                    db.Quotes.Add(quote);
                    db.SaveChanges();
                }

                if (!db.QuoteItems.Any(q => q.QuoteId == quote.Id && q.ProductId == product.Id))
                    db.QuoteItems.Add(new QuoteItem { QuoteId = quote.Id, ProductId = product.Id, Quantity = 1, UnitPrice = product.Price });

                var contract = db.Contracts.FirstOrDefault(c => c.QuoteId == quote.Id);

                if (contract == null)
                {
                    contract = new Contract
                    {
                        QuoteId = quote.Id,
                        CustomerId = customer.Id,
                        StartDate = i == 0 ? date : date.AddDays(-30),
                        EndDate = i == 1 ? date.AddDays(20) : date.AddYears(1),
                        PaymentPeriod = 30,
                        Status = "Active",
                        SignedAt = i == 0 ? today : today.AddDays(-30)
                    };

                    db.Contracts.Add(contract);
                    db.SaveChanges();
                }

                if (!db.ContractItems.Any(c => c.ContractId == contract.Id && c.ProductId == product.Id))
                    db.ContractItems.Add(new ContractItem { ContractId = contract.Id, ProductId = product.Id, Quantity = 1, UnitPrice = product.Price });

                if (i == 0)
                {
                    if (!db.QuoteItems.Any(q => q.QuoteId == quote.Id && q.ProductId == beans.Id))
                        db.QuoteItems.Add(new QuoteItem { QuoteId = quote.Id, ProductId = beans.Id, Quantity = 2, UnitPrice = beans.Price });

                    if (!db.ContractItems.Any(c => c.ContractId == contract.Id && c.ProductId == beans.Id))
                        db.ContractItems.Add(new ContractItem { ContractId = contract.Id, ProductId = beans.Id, Quantity = 2, UnitPrice = beans.Price });
                }

                string serial = i == 0 ? "BR-2026-001" : $"BR-DASH-DEMO-{i:D2}";

                var machine = db.Machines.FirstOrDefault(m => m.SerialNumber == serial);

                if (machine == null)
                {
                    machine = new Machine
                    {
                        ProductId = product.Id,
                        ContractId = contract.Id,
                        SerialNumber = serial,
                        Status = "Active"
                    };

                    db.Machines.Add(machine);
                    db.SaveChanges();
                }

                string invoiceNumber = i == 0 ? "FAC-2026-001" : $"FAC-DASH-DEMO-{i:D2}";
                bool paid = i == 0 || i == 5;

                if (!db.Invoices.Any(f => f.InvoiceNumber == invoiceNumber))
                {
                    db.Invoices.Add(new Invoice
                    {
                        ContractId = contract.Id,
                        InvoiceNumber = invoiceNumber,
                        InvoiceDate = date.AddDays(dueDays[i] - 30),
                        DueDate = date.AddDays(dueDays[i]),
                        TotalAmount = amounts[i],
                        PaymentStatus = paid ? "Paid" : "Open",
                        PaidAt = paid ? today : null
                    });
                }

                var appointment = db.MaintenanceAppointments.FirstOrDefault(a => a.MachineId == machine.Id && a.Notes == notes[i]);

                if (appointment == null)
                {
                    appointment = new MaintenanceAppointment
                    {
                        MachineId = machine.Id,
                        EmployeeId = mechanic.Id,
                        ScheduledDate = appointments[i],
                        Status = "Planned",
                        Notes = notes[i]
                    };

                    db.MaintenanceAppointments.Add(appointment);
                    db.SaveChanges();
                }

                if (i < 4 && !db.WorkOrders.Any(w => w.AppointmentId == appointment.Id))
                {
                    db.WorkOrders.Add(new WorkOrder
                    {
                        AppointmentId = appointment.Id,
                        MachineId = machine.Id,
                        EmployeeId = mechanic.Id,
                        Description = i == 0 ? "Koffiemachine reinigen en waterfilter controleren" : notes[i],
                        Status = "Open",
                        CreatedAt = today
                    });
                }

                db.SaveChanges();
            }
        }

        private static void SeedOtherData(AppDbContext db)
        {
            var customer = db.Customers.First(c => c.Email == "bakkerij@example.com");
            var finance = db.Employees.First(e => e.Email == "finance@barroc.test");
            var buyer = db.Employees.First(e => e.Email == "inkoop@barroc.test");
            var mechanic = db.Employees.First(e => e.Email == "maintenance@barroc.test");

            var product = db.Products.First(p => p.Name == "Barroc Basic");
            var beans = db.Products.First(p => p.Name == "Arabica koffiebonen 1kg");
            var filter = db.Products.First(p => p.Name == "Waterfilter");

            var quote = db.Quotes.First(q => q.CustomerId == customer.Id && q.Notes == "Offerte voor koffiemachine en koffiebonen");
            var contract = db.Contracts.First(c => c.QuoteId == quote.Id);
            var machine = db.Machines.First(m => m.SerialNumber == "BR-2026-001");
            var appointment = db.MaintenanceAppointments.First(a => a.MachineId == machine.Id && a.Notes == "Periodiek onderhoud");
            var workOrder = db.WorkOrders.First(w => w.AppointmentId == appointment.Id);

            if (!db.CreditAssessments.Any(c => c.CustomerId == customer.Id))
                db.CreditAssessments.Add(new CreditAssessment { CustomerId = customer.Id, EmployeeId = finance.Id, Result = "Approved", Notes = "Fictieve BKR-controle", AssessedAt = DateTime.Now });

            if (!db.StockMovements.Any(s => s.ProductId == product.Id && s.MovementType == "In"))
                db.StockMovements.Add(new StockMovement { ProductId = product.Id, EmployeeId = buyer.Id, Quantity = 10, MovementType = "In", CreatedAt = DateTime.Now });

            if (!db.StockMovements.Any(s => s.ProductId == beans.Id && s.MovementType == "In"))
                db.StockMovements.Add(new StockMovement { ProductId = beans.Id, EmployeeId = buyer.Id, Quantity = 100, MovementType = "In", CreatedAt = DateTime.Now });

            var request = db.PurchaseRequests.FirstOrDefault(p => p.WorkOrderId == workOrder.Id);

            if (request == null)
            {
                request = new PurchaseRequest
                {
                    WorkOrderId = workOrder.Id,
                    RequestedBy = mechanic.Id,
                    Status = "Pending",
                    RequestDate = DateTime.Now
                };

                db.PurchaseRequests.Add(request);
                db.SaveChanges();
            }

            if (!db.PurchaseRequestItems.Any(p => p.RequestId == request.Id && p.ProductId == filter.Id))
                db.PurchaseRequestItems.Add(new PurchaseRequestItem { RequestId = request.Id, ProductId = filter.Id, Quantity = 2 });

            var order = db.Orders.FirstOrDefault(o => o.ContractId == contract.Id);

            if (order == null)
            {
                order = new Order
                {
                    ContractId = contract.Id,
                    OrderDate = DateOnly.FromDateTime(DateTime.Today),
                    Status = "Processing"
                };

                db.Orders.Add(order);
                db.SaveChanges();
            }

            if (!db.Deliveries.Any(d => d.OrderId == order.Id))
            {
                db.Deliveries.Add(new Delivery
                {
                    OrderId = order.Id,
                    EmployeeId = mechanic.Id,
                    DeliveryDate = DateTime.Today.AddDays(2),
                    InstallationDate = DateTime.Today.AddDays(2),
                    Status = "Planned",
                    CustomerConfirmed = false
                });
            }

            db.SaveChanges();
        }

        private static void NormalizeValues(AppDbContext db)
        {
            foreach (var p in db.Products.ToList())
            {
                if (p.Type == "Koffiemachine") p.Type = "Machine";
                if (p.Type == "Koffiebonen") p.Type = "CoffeeBeans";
                if (p.Type == "Onderdeel") p.Type = "Part";
            }

            foreach (var c in db.Customers.Where(c => c.PaymentMethod == "Factuur").ToList())
                c.PaymentMethod = "Invoice";

            foreach (var q in db.Quotes.Where(q => q.Status == "Goedgekeurd").ToList())
                q.Status = "Approved";

            foreach (var c in db.Contracts.Where(c => c.Status == "Actief").ToList())
                c.Status = "Active";

            foreach (var m in db.Machines.Where(m => m.Status == "Actief").ToList())
                m.Status = "Active";

            foreach (var a in db.MaintenanceAppointments.Where(a => a.Status == "Gepland").ToList())
                a.Status = "Planned";

            foreach (var a in db.CreditAssessments.Where(a => a.Result == "Goedgekeurd").ToList())
                a.Result = "Approved";

            foreach (var r in db.PurchaseRequests.Where(r => r.Status == "In afwachting").ToList())
                r.Status = "Pending";

            foreach (var i in db.Invoices.ToList())
            {
                if (i.PaymentStatus == "Betaald") i.PaymentStatus = "Paid";
                if (i.PaymentStatus == "Openstaand") i.PaymentStatus = "Open";
                if (i.PaymentStatus == "Verlopen") i.PaymentStatus = "Overdue";
                if (i.PaymentStatus == "Geannuleerd") i.PaymentStatus = "Cancelled";
            }

            foreach (var o in db.Orders.Where(o => o.Status == "In behandeling").ToList())
                o.Status = "Processing";

            foreach (var d in db.Deliveries.Where(d => d.Status == "Gepland").ToList())
                d.Status = "Planned";

            db.SaveChanges();
        }
    }
}