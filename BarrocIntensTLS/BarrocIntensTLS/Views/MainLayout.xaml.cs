
using BarrocIntensTLS.Services;
using BarrocIntensTLS.Views;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using System;

namespace BarrocIntensTLS
{
    public sealed partial class MainLayout : Page
    {
        public MainLayout()
        {
            InitializeComponent();

            var employee = UserSession.CurrentEmployee;

            if (employee == null)
            {
                Frame.Navigate(typeof(MainPage));
                return;
            }

            SidebarName.Text = employee.Name;
            TopBarName.Text = employee.Name;

            AccountRoleText.Text =
                $"Medewerker · {employee.Role ?? "Geen rol"}";

            DateText.Text = DateTime.Now.ToString("dd/MM/yyyy");

            ContentFrame.Navigate(typeof(DashboardPage));
        }

        private void NavigationButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (sender is not Button selectedButton)
                return;

            Button[] navigationButtons =
            {
                DashboardNavButton,
                SalesNavButton,
                FinanceNavButton,
                InkoopNavButton,
                MaintenanceNavButton,
                CustomersNavButton
            };

            foreach (Button button in navigationButtons)
            {
                button.Background =
                    new SolidColorBrush(Colors.Transparent);

                button.Foreground =
                    new SolidColorBrush(Colors.LightGray);
            }

            selectedButton.Background =
                new SolidColorBrush(Colors.White);

            selectedButton.Foreground =
                new SolidColorBrush(Colors.Black);

            string selectedPage = selectedButton.Tag?.ToString() ?? "";

            switch (selectedPage)
            {
                case "Dashboard":
                    ContentFrame.Navigate(typeof(DashboardPage));
                    PageBreadcrumbText.Text = "Werkruimte  /  Dashboard";
                    break;

                case "Sales":
                    break;

                case "Finance":
                    break;

                case "Inkoop":
                    break;

                case "Maintenance":
                    break;

                case "Klantenbeheer":
                    ContentFrame.Navigate(typeof(CustomersPage));
                    PageBreadcrumbText.Text = "Werkruimte  /  Klantenbeheer";
                    break;
            }
        }

        private void TopAccountButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            AccountFlyout.ShowAt(TopAccountButton);
        }

        private void AccountFlyout_Opened(
            object sender,
            object e)
        {
            DropdownArrow.Glyph = "\uE70E";
        }

        private void AccountFlyout_Closed(
            object sender,
            object e)
        {
            DropdownArrow.Glyph = "\uE70D";
        }

        private void LogoutButton_Click(
            object sender,
            RoutedEventArgs e)
        {
            UserSession.CurrentEmployee = null;

            Frame.Navigate(typeof(MainPage));
        }
    }
}
