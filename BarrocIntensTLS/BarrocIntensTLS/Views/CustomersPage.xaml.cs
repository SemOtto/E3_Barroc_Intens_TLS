using System.Diagnostics;
using BarrocIntensTLS.Models;
using BarrocIntensTLS.Services;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace BarrocIntensTLS.Views;

public sealed partial class CustomersPage : Page
{
    private readonly CustomerService _customerService = new();
    private readonly List<Customer> _customers = new();

    private bool _isBusy;

    public CustomersPage()
    {
        InitializeComponent();
    }

    private async void CustomersPage_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        await RefreshCustomersAsync();
    }

    private void LayoutGrid_SizeChanged(
        object sender,
        SizeChangedEventArgs e)
    {
        if (FormColumn is null ||
            OverviewColumn is null ||
            OverviewCard is null)
        {
            return;
        }

        var isWide = e.NewSize.Width >= 900;

        FormColumn.Width = new GridLength(
            isWide ? 5 : 1,
            GridUnitType.Star);

        OverviewColumn.Width = isWide
            ? new GridLength(6, GridUnitType.Star)
            : new GridLength(0);

        LayoutGrid.ColumnSpacing = isWide ? 16 : 0;

        Grid.SetRow(OverviewCard, isWide ? 2 : 3);
        Grid.SetColumn(OverviewCard, isWide ? 1 : 0);
    }

    private async void RefreshButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        await RefreshCustomersAsync();
    }

    private async Task RefreshCustomersAsync()
    {
        if (_isBusy)
        {
            return;
        }

        SetBusy(true);
        StatusInfoBar.IsOpen = false;

        try
        {
            await LoadCustomersAsync(
                (CustomersListView.SelectedItem as Customer)?.Id);
        }
        catch (Exception exception)
        {
            Debug.WriteLine(exception);

            ShowStatus(
                InfoBarSeverity.Error,
                "Klanten laden mislukt",
                "Controleer de databaseverbinding en of de bestaande migration is uitgevoerd. Probeer daarna opnieuw.");
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task LoadCustomersAsync(int? selectedId)
    {
        var customers = await _customerService.GetCustomersAsync();

        _customers.Clear();
        _customers.AddRange(customers);

        UpdateCustomerList(selectedId);
    }

    private void UpdateCustomerList(int? selectedId)
    {
        var sortedCustomers = _customers
            .OrderBy(customer => customer.Name)
            .ThenBy(customer => customer.Id)
            .ToList();

        CustomersListView.ItemsSource = sortedCustomers;

        CustomersListView.SelectedItem = sortedCustomers
            .FirstOrDefault(customer => customer.Id == selectedId);

        if (CustomersListView.SelectedItem is Customer selectedCustomer)
        {
            CustomersListView.ScrollIntoView(selectedCustomer);
        }

        CustomerCountTextBlock.Text =
            $"{sortedCustomers.Count} klant(en)";

        EmptyTextBlock.Visibility =
            sortedCustomers.Count == 0
                ? Visibility.Visible
                : Visibility.Collapsed;
    }

    private async void SaveButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_isBusy)
        {
            return;
        }

        var customer = new Customer
        {
            Name = NameTextBox.Text.Trim(),
            Address = AddressTextBox.Text.Trim(),
            PostalCode = OptionalValue(PostalCodeTextBox.Text),
            City = OptionalValue(CityTextBox.Text),
            Email = EmailTextBox.Text.Trim(),
            Phone = PhoneTextBox.Text.Trim(),
            PaymentMethod = PaymentMethodTextBox.Text.Trim()
        };

        StatusInfoBar.IsOpen = false;

        var errors = CustomerValidator.Validate(customer);

        ValidationInfoBar.Message = string.Join("\n", errors);
        ValidationInfoBar.IsOpen = errors.Count > 0;

        if (errors.Count > 0)
        {
            return;
        }

        SetBusy(true);

        try
        {
            try
            {
                await _customerService.AddCustomerAsync(customer);
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);

                ShowStatus(
                    InfoBarSeverity.Error,
                    "Opslaan mislukt",
                    "De opslag kon niet worden bevestigd. Vernieuw het overzicht om te controleren of de klant is opgeslagen voordat je opnieuw probeert.");

                return;
            }

            ClearForm();

            _customers.Add(customer);
            UpdateCustomerList(customer.Id);

            try
            {
                await LoadCustomersAsync(customer.Id);

                ShowStatus(
                    InfoBarSeverity.Success,
                    "Klant opgeslagen",
                    $"{customer.Name} is toegevoegd aan het klantenoverzicht.");
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);

                ShowStatus(
                    InfoBarSeverity.Warning,
                    "Klant opgeslagen",
                    "De klant is opgeslagen, maar het volledige overzicht kon niet worden vernieuwd. Probeer Vernieuwen.");
            }
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void CustomersListView_SelectionChanged(
        object sender,
        SelectionChangedEventArgs e)
    {
        if (CustomersListView.SelectedItem is not Customer customer)
        {
            SelectedCustomerTextBlock.Text =
                "Nog geen klant geselecteerd.";

            return;
        }

        var details = new[]
        {
            $"Naam / bedrijfsnaam: {DisplayValue(customer.Name)}",
            $"Adres: {DisplayValue(customer.Address)}",
            $"Postcode: {DisplayValue(customer.PostalCode)}",
            $"Plaats: {DisplayValue(customer.City)}",
            $"E-mailadres: {DisplayValue(customer.Email)}",
            $"Telefoonnummer: {DisplayValue(customer.Phone)}",
            $"Betaalwijze: {DisplayValue(customer.PaymentMethod)}"
        };

        SelectedCustomerTextBlock.Text =
            string.Join("\n", details);
    }

    private void ClearButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ClearForm();

        StatusInfoBar.IsOpen = false;
    }

    private void ClearForm()
    {
        NameTextBox.Text = string.Empty;
        AddressTextBox.Text = string.Empty;
        PostalCodeTextBox.Text = string.Empty;
        CityTextBox.Text = string.Empty;
        EmailTextBox.Text = string.Empty;
        PhoneTextBox.Text = string.Empty;
        PaymentMethodTextBox.Text = string.Empty;

        ValidationInfoBar.IsOpen = false;
    }

    private void SetBusy(bool isBusy)
    {
        _isBusy = isBusy;

        BusyProgressBar.Visibility = isBusy
            ? Visibility.Visible
            : Visibility.Collapsed;

        SaveButton.IsEnabled = !isBusy;
        ClearButton.IsEnabled = !isBusy;
        RefreshButton.IsEnabled = !isBusy;

        NameTextBox.IsEnabled = !isBusy;
        AddressTextBox.IsEnabled = !isBusy;
        PostalCodeTextBox.IsEnabled = !isBusy;
        CityTextBox.IsEnabled = !isBusy;
        EmailTextBox.IsEnabled = !isBusy;
        PhoneTextBox.IsEnabled = !isBusy;
        PaymentMethodTextBox.IsEnabled = !isBusy;
    }

    private void ShowStatus(
        InfoBarSeverity severity,
        string title,
        string message)
    {
        StatusInfoBar.Severity = severity;
        StatusInfoBar.Title = title;
        StatusInfoBar.Message = message;
        StatusInfoBar.IsOpen = true;
    }

    private static string? OptionalValue(string value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }

    private static string DisplayValue(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? "Niet ingevuld"
            : value;
    }
}
