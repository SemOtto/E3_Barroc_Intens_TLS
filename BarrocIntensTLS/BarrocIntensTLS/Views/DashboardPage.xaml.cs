using BarrocIntensTLS.Data;
using BarrocIntensTLS.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;
using System.Globalization;
using System.Linq;

namespace BarrocIntensTLS.Views
{
    public sealed partial class DashboardPage : Page
    {
        private bool _showAllCustomers = false;

        public DashboardPage()
        {
            InitializeComponent();

            AvailableDepartmentText.Text =
                "Beschikbare afdeling: " +
                (UserSession.CurrentEmployee?.Role ?? "Geen");

            Loaded += DashboardPage_Loaded;
        }

        private async void DashboardPage_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new AppDbContext();

                DateTime today = DateTime.Today;
                DateOnly date = DateOnly.FromDateTime(today);

                DateTime monthStart = new DateTime(today.Year, today.Month, 1);
                DateTime weekStart = today;

                while (weekStart.DayOfWeek != DayOfWeek.Monday)
                    weekStart = weekStart.AddDays(-1);

                DateTime weekEnd = weekStart.AddDays(7);

                var customers = await db.Customers.AsNoTracking()
                    .Where(c => c.IsActive == true)
                    .OrderBy(c => c.Name)
                    .ToListAsync();

                var contracts = await db.Contracts.AsNoTracking()
                    .Where(c => c.Status == "Active")
                    .ToListAsync();

                var invoices = await db.Invoices.AsNoTracking().ToListAsync();

                var openInvoices = invoices
                    .Where(i => i.PaymentStatus != null &&
                                i.PaymentStatus != "Paid" &&
                                i.PaymentStatus != "Cancelled")
                    .ToList();

                var overdueInvoices = openInvoices
                    .Where(i => i.DueDate < date)
                    .ToList();

                var products = await db.Products.AsNoTracking()
                    .OrderBy(p => p.Name)
                    .ToListAsync();

                var machines = products
                    .Where(p => p.Type == "Machine")
                    .ToList();

                var installedMachines = await db.Machines.AsNoTracking()
                    .ToListAsync();

                var appointments = await db.MaintenanceAppointments.AsNoTracking()
                    .Where(a => a.Status == "Planned" || a.Status == "InProgress")
                    .OrderBy(a => a.ScheduledDate)
                    .ToListAsync();

                var todayAppointments = appointments
                    .Where(a => a.ScheduledDate >= today &&
                                a.ScheduledDate < today.AddDays(1))
                    .ToList();

                var employees = await db.Employees
                    .Select(e => new { e.Id, e.Name })
                    .ToListAsync();

                int openWorkOrders = await db.WorkOrders
                    .CountAsync(w => w.Status == "Open");

                int lowStockParts = products.Count(p =>
                    p.Type == "Part" && p.StockQuantity < 5);

                int lowStockMachines = machines.Count(p =>
                    p.StockQuantity < 5);

                int stock = machines
                    .Where(p => p.IsAvailable == true && p.StockQuantity > 0)
                    .Sum(p => p.StockQuantity ?? 0);

                CustomerCountText.Text = customers.Count.ToString();

                CustomerInfoText.Text =
                    $"+ {customers.Count(c => c.CreatedAt >= monthStart && c.CreatedAt < monthStart.AddMonths(1))} deze maand";

                ContractCountText.Text = contracts.Count.ToString();

                ContractInfoText.Text =
                    $"{contracts.Count(c => c.EndDate >= date && c.EndDate <= date.AddDays(30))} lopen binnen 30 dagen af";

                InvoiceAmountText.Text = FormatMoney(
                    openInvoices.Sum(i => i.TotalAmount ?? 0));

                InvoiceInfoText.Text =
                    $"{openInvoices.Count} facturen · {overdueInvoices.Count} verlopen";

                StockCountText.Text = stock.ToString();

                StockInfoText.Text =
                    $"{lowStockMachines} onder minimumvoorraad";

                MaintenanceCountText.Text = appointments.Count(a =>
                    a.ScheduledDate >= weekStart &&
                    a.ScheduledDate < weekEnd).ToString();

                MaintenanceInfoText.Text =
                    $"{todayAppointments.Count} afspraken vandaag";

                CustomerList.Children.Clear();
                MaintenanceList.Children.Clear();
                MachineList.Children.Clear();
                NotificationList.Children.Clear();

                foreach (var customer in customers)
                {
                    var contract = contracts
                        .Where(c => c.CustomerId == customer.Id)
                        .OrderByDescending(c => c.StartDate)
                        .FirstOrDefault();

                    string contractText = "Geen actief contract";
                    string paymentText = "Niet van toepassing";
                    string nextStep = "Klant opvolgen";

                    if (contract != null)
                    {
                        contractText = $"#{contract.Id}";

                        var customerInvoices = invoices
                            .Where(i => i.ContractId == contract.Id)
                            .ToList();

                        var openInvoice = openInvoices
                            .FirstOrDefault(i => i.ContractId == contract.Id);

                        var overdueInvoice = overdueInvoices
                            .Where(i => i.ContractId == contract.Id)
                            .OrderBy(i => i.DueDate)
                            .FirstOrDefault();

                        bool maintenanceToday = todayAppointments.Any(a =>
                            installedMachines.Any(m =>
                                m.Id == a.MachineId &&
                                m.ContractId == contract.Id));

                        nextStep = "Geen actie nodig";
                        paymentText = "Geen factuur";

                        if (customerInvoices.Any(i => i.PaymentStatus == "Paid"))
                            paymentText = "Betaald";

                        if (openInvoice != null)
                        {
                            paymentText = "Openstaand";
                            nextStep = "Betaling opvolgen";
                        }

                        if (maintenanceToday)
                            nextStep = "Onderhoud vandaag";

                        if (overdueInvoice != null)
                        {
                            int days = date.DayNumber -
                                overdueInvoice.DueDate.GetValueOrDefault().DayNumber;

                            paymentText = $"{days} dagen verlopen";
                            nextStep = "Betaling opvolgen";
                        }
                    }

                    AddRow(CustomerList, customer.Name,
                        contractText, paymentText, nextStep);
                }

                UpdateCustomerFilter();

                foreach (var appointment in todayAppointments)
                {
                    var machine = installedMachines
                        .FirstOrDefault(m => m.Id == appointment.MachineId);

                    var contract = contracts
                        .FirstOrDefault(c => c.Id == machine?.ContractId);

                    var customer = customers
                        .FirstOrDefault(c => c.Id == contract?.CustomerId);

                    var employee = employees
                        .FirstOrDefault(e => e.Id == appointment.EmployeeId);

                    string time = appointment.ScheduledDate?.ToString("HH:mm") ?? "-";
                    string customerName = customer?.Name ?? machine?.SerialNumber ?? "Onbekend";
                    string employeeName = employee?.Name ?? "Niet toegewezen";
                    string status = appointment.Status == "InProgress" ? "Bezig" : "Gepland";

                    AddDetail(
                        MaintenanceList,
                        $"{time}  {customerName} · {status}",
                        $"{employeeName} · {appointment.Notes}");
                }

                if (todayAppointments.Count == 0)
                    AddDetail(MaintenanceList,
                        "Geen onderhoud gepland voor vandaag.", "");

                MaintenanceSummaryText.Text =
                    $"{todayAppointments.Count} afspraken vandaag";

                int totalRented = 0;

                foreach (var product in machines)
                {
                    int available = product.IsAvailable == true
                        ? Math.Max(0, product.StockQuantity ?? 0)
                        : 0;

                    int rented = installedMachines.Count(m =>
                        m.ProductId == product.Id &&
                        m.Status == "Active" &&
                        contracts.Any(c => c.Id == m.ContractId));

                    totalRented += rented;

                    AddRow(MachineList, product.Name,
                        available.ToString(), rented.ToString());
                }

                MachineSummaryText.Text =
                    $"{stock} beschikbaar · {totalRented} verhuurd";

                if (overdueInvoices.Count > 0)
                {
                    decimal overdueAmount = overdueInvoices
                        .Sum(i => i.TotalAmount ?? 0);

                    AddDetail(NotificationList,
                        $"{overdueInvoices.Count} facturen zijn verlopen",
                        $"Finance · {FormatMoney(overdueAmount)} openstaand");
                }

                if (lowStockParts > 0)
                {
                    AddDetail(NotificationList,
                        $"{lowStockParts} onderdelen onder minimumvoorraad",
                        "Inkoop · Voorraad controleren");
                }

                if (openWorkOrders > 0)
                {
                    AddDetail(NotificationList,
                        $"{openWorkOrders} openstaande werkorders",
                        "Maintenance · Werkzaamheden opvolgen");
                }

                if (NotificationList.Children.Count == 0)
                    AddDetail(NotificationList, "Geen bijzonderheden.", "");
            }
            catch (Exception ex)
            {
                CustomerCountText.Text = "-";
                ContractCountText.Text = "-";
                InvoiceAmountText.Text = "-";
                StockCountText.Text = "-";
                MaintenanceCountText.Text = "-";

                CustomerInfoText.Text = "";
                ContractInfoText.Text = "";
                InvoiceInfoText.Text = "";
                StockInfoText.Text = "";
                MaintenanceInfoText.Text = "";

                CustomerList.Children.Clear();
                MaintenanceList.Children.Clear();
                MachineList.Children.Clear();
                NotificationList.Children.Clear();

                CustomerSummaryText.Text = "";
                MachineSummaryText.Text = "";
                MaintenanceSummaryText.Text = "";

                AddDetail(NotificationList,
                    "Dashboardgegevens konden niet worden geladen.", "");

                System.Diagnostics.Debug.WriteLine(ex);
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateCustomerFilter();
        }

        private void ShowCustomersButton_Click(object sender, RoutedEventArgs e)
        {
            _showAllCustomers = !_showAllCustomers;

            ShowCustomersButton.Content = _showAllCustomers
                ? "Minder klanten"
                : "Alle klanten →";

            UpdateCustomerFilter();
        }

        private void UpdateCustomerFilter()
        {
            if (CustomerList == null || CustomerSummaryText == null ||
                SearchBox == null)
                return;

            string search = SearchBox.Text.Trim();
            int visible = 0;

            foreach (var child in CustomerList.Children)
            {
                if (child is not Border row)
                    continue;

                string name = row.Tag?.ToString() ?? "";

                bool matches = name.Contains(
                    search, StringComparison.OrdinalIgnoreCase);

                bool show = matches &&
                    (_showAllCustomers || search.Length > 0 || visible < 5);

                row.Visibility = show
                    ? Visibility.Visible
                    : Visibility.Collapsed;

                if (show)
                    visible++;
            }

            ShowCustomersButton.IsEnabled = search.Length == 0;

            CustomerSummaryText.Text =
                $"{visible} van {CustomerList.Children.Count} klantdossiers weergegeven";
        }

        private void AddRow(StackPanel panel, params string[] values)
        {
            Grid grid = new Grid();
            grid.Padding = new Thickness(8, 12, 8, 12);
            grid.ColumnSpacing = 4;

            for (int i = 0; i < values.Length; i++)
            {
                double width = i == 0 ? 2 : 1;

                if (values.Length == 4 && i == 2)
                    width = 1.5;

                if (values.Length == 4 && i == 3)
                    width = 1.7;

                grid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(width, GridUnitType.Star)
                });

                TextBlock text = new TextBlock();
                text.Text = values[i];
                text.FontSize = 12;
                text.TextWrapping = TextWrapping.Wrap;

                Grid.SetColumn(text, i);
                grid.Children.Add(text);
            }

            Border row = new Border();
            row.Tag = values[0];
            row.Child = grid;
            row.BorderBrush = new SolidColorBrush(Colors.Gainsboro);
            row.BorderThickness = new Thickness(0, 0, 0, 1);

            panel.Children.Add(row);
        }

        private void AddDetail(StackPanel panel, string title, string description)
        {
            StackPanel item = new StackPanel();
            item.Spacing = 4;

            item.Children.Add(new TextBlock
            {
                Text = title,
                FontSize = 13,
                TextWrapping = TextWrapping.Wrap
            });

            if (!string.IsNullOrEmpty(description))
            {
                item.Children.Add(new TextBlock
                {
                    Text = description,
                    FontSize = 11,
                    Foreground = new SolidColorBrush(Colors.Gray),
                    TextWrapping = TextWrapping.Wrap
                });
            }

            panel.Children.Add(item);
        }

        private string FormatMoney(decimal amount)
        {
            return amount.ToString("C2",
                CultureInfo.GetCultureInfo("nl-NL"));
        }
    }
}