using BarrocIntensTLS.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using BarrocIntensTLS.Services;
using System;
using System.Globalization;
using System.Linq;

namespace BarrocIntensTLS.Views
{
    public sealed partial class DashboardPage : Page
    {
        public DashboardPage()
        {
            InitializeComponent();

            var employee = UserSession.CurrentEmployee;

            string department = employee?.Role switch
            {
                "Sales" => "Sales",
                "Finance" => "Finance",
                "Inkoop" => "Inkoop",
                "Maintenance" => "Maintenance",
                _ => "Geen beschikbare afdeling"
            };

            AvailableDepartmentText.Text =
                $"Beschikbare afdeling: {department}";

            Loaded += DashboardPage_Loaded;
        }

        private async void DashboardPage_Loaded(
            object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new AppDbContext();

                DateTime today = DateTime.Today;
                DateTime tomorrow = today.AddDays(1);

                int dayOffset = ((int)today.DayOfWeek + 6) % 7;
                DateTime weekStart = today.AddDays(-dayOffset);
                DateTime weekEnd = weekStart.AddDays(7);

                var activeCustomers = db.Customers
                    .AsNoTracking()
                    .Where(c => c.IsActive == true);

                CustomerCountText.Text =
                    (await activeCustomers.CountAsync()).ToString();

                var activeContracts = db.Contracts
                    .AsNoTracking()
                    .Where(c => c.Status == "Active");

                ContractCountText.Text =
                    (await activeContracts.CountAsync()).ToString();

                var outstandingInvoices = db.Invoices
                    .AsNoTracking()
                    .Where(i => i.PaymentStatus != null &&
                                i.PaymentStatus != "Paid" &&
                                i.PaymentStatus != "Cancelled");

                decimal invoiceAmount = await outstandingInvoices
                    .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;

                InvoiceAmountText.Text = invoiceAmount.ToString(
                    "C2", CultureInfo.GetCultureInfo("nl-NL"));

                var machines = await db.Products
                    .AsNoTracking()
                    .Where(p => p.Type == "Machine")
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                var availableMachines = machines
                    .Where(p => p.IsAvailable == true &&
                                p.StockQuantity > 0)
                    .ToList();

                StockCountText.Text = availableMachines
                    .Sum(p => (int?)p.StockQuantity ?? 0)
                    .ToString();

                var plannedMaintenance = db.MaintenanceAppointments
                    .AsNoTracking()
                    .Where(a => a.Status == "Planned");

                MaintenanceCountText.Text = (await plannedMaintenance
                    .CountAsync(a => a.ScheduledDate >= weekStart &&
                                     a.ScheduledDate < weekEnd))
                    .ToString();

                CustomerList.Children.Clear();
                MaintenanceList.Children.Clear();
                MachineList.Children.Clear();
                NotificationList.Children.Clear();

                var customers = await activeCustomers
                    .OrderBy(c => c.Name)
                    .Take(5)
                    .Select(c => new
                    {
                        c.Name,
                        ContractCount = db.Contracts.Count(
                            contract => contract.CustomerId == c.Id &&
                                        contract.Status == "Active")
                    })
                    .ToListAsync();

                foreach (var customer in customers)
                {
                    AddRow(
                        CustomerList,
                        customer.Name,
                        customer.ContractCount.ToString(),
                        "Actief");
                }

                if (customers.Count == 0)
                {
                    AddMessage(CustomerList,
                        "Geen actieve klantdossiers.");
                }

                var appointments = await (
                    from appointment in plannedMaintenance
                    join machine in db.Machines
                        on appointment.MachineId equals machine.Id
                    where appointment.ScheduledDate >= today &&
                          appointment.ScheduledDate < tomorrow
                    orderby appointment.ScheduledDate
                    select new
                    {
                        appointment.ScheduledDate,
                        machine.SerialNumber
                    })
                    .ToListAsync();

                foreach (var appointment in appointments)
                {
                    string time = ((DateTime?)appointment.ScheduledDate)
                        ?.ToString("HH:mm") ?? "-";

                    AddRow(
                        MaintenanceList,
                        appointment.SerialNumber ?? "Machine",
                        time);
                }

                if (appointments.Count == 0)
                {
                    AddMessage(MaintenanceList,
                        "Geen onderhoud gepland voor vandaag.");
                }

                foreach (var machine in availableMachines)
                {
                    AddRow(
                        MachineList,
                        machine.Name,
                        machine.StockQuantity.ToString() ?? "0");
                }

                if (availableMachines.Count == 0)
                {
                    AddMessage(MachineList,
                        "Geen machines beschikbaar.");
                }

                int invoiceCount =
                    await outstandingInvoices.CountAsync();

                int openWorkOrders = await db.WorkOrders
                    .CountAsync(w => w.Status == "Open");

                int outOfStock = machines
                    .Count(p => p.StockQuantity <= 0);

                if (invoiceCount > 0)
                {
                    AddMessage(NotificationList,
                        $"{invoiceCount} openstaande facturen.");
                }

                if (openWorkOrders > 0)
                {
                    AddMessage(NotificationList,
                        $"{openWorkOrders} openstaande werkorders.");
                }

                if (outOfStock > 0)
                {
                    AddMessage(NotificationList,
                        $"{outOfStock} machinemodellen niet op voorraad.");
                }

                if (NotificationList.Children.Count == 0)
                {
                    AddMessage(NotificationList,
                        "Geen bijzonderheden.");
                }
            }
            catch (Exception ex)
            {
                CustomerCountText.Text = "-";
                ContractCountText.Text = "-";
                InvoiceAmountText.Text = "-";
                StockCountText.Text = "-";
                MaintenanceCountText.Text = "-";

                CustomerList.Children.Clear();
                MaintenanceList.Children.Clear();
                MachineList.Children.Clear();
                NotificationList.Children.Clear();

                AddMessage(NotificationList,
                    "Dashboardgegevens konden niet worden geladen.");

                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private static void AddRow(
            StackPanel panel, params string[] values)
        {
            var grid = new Grid
            {
                Padding = new Thickness(12, 4, 12, 4),
                ColumnSpacing = 4
            };

            for (int i = 0; i < values.Length; i++)
            {
                grid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(
                        i == 0 ? 2 : 1,
                        GridUnitType.Star)
                });

                var text = new TextBlock
                {
                    Text = values[i],
                    FontSize = 12,
                    TextWrapping = TextWrapping.Wrap
                };

                Grid.SetColumn(text, i);
                grid.Children.Add(text);
            }

            panel.Children.Add(grid);
        }

        private static void AddMessage(
            StackPanel panel, string message)
        {
            panel.Children.Add(new TextBlock
            {
                Text = message,
                FontSize = 12,
                TextWrapping = TextWrapping.Wrap
            });
        }
    }
}