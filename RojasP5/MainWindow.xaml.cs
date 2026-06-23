// =======================================================
// Name: Randall Rojas
// Email: rrojas5@student.cnm.edu
// Program: RojasP5
// File: MainWindow.xaml.cs
// Purpose: Main WPF order form for the Spacely Sprocket
// Order Manager application.
// =======================================================

using Microsoft.Win32;
using System.IO;
using System.Text;
using System.Windows;

namespace RojasP5
{
    public partial class MainWindow : Window
    {
        private SprocketOrder order;

        public MainWindow()
        {
            InitializeComponent();
            order = new SprocketOrder();
            RefreshOrderDisplay();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            SprocketForm sprocketForm = new SprocketForm();
            sprocketForm.Owner = this;

            bool? result = sprocketForm.ShowDialog();

            if (result == true && sprocketForm.NewSprocket != null)
            {
                order.Add(sprocketForm.NewSprocket);
                RefreshOrderDisplay();
            }
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (lbSprockets.SelectedItem == null)
            {
                MessageBox.Show("Please select a sprocket to remove.");
                return;
            }

            MessageBoxResult result = MessageBox.Show(
                "Are you sure you want to remove this sprocket?",
                "Confirm Remove",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                Sprocket selectedSprocket = (Sprocket)lbSprockets.SelectedItem;
                order.Remove(selectedSprocket);
                RefreshOrderDisplay();
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            UpdateOrderCustomerInformation();

            if (string.IsNullOrWhiteSpace(order.CustomerName))
            {
                MessageBox.Show("Please enter a customer name before saving.");
                return;
            }

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            saveFileDialog.Title = "Save Sprocket Order";
            saveFileDialog.FileName = "SprocketOrder.txt";

            if (saveFileDialog.ShowDialog() == true)
            {
                File.WriteAllText(saveFileDialog.FileName, BuildOrderFileText());
                MessageBox.Show("Order saved successfully.");
            }
        }

        private void chkLocalPickup_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (chkLocalPickup.IsChecked == true)
            {
                spAddress.Visibility = Visibility.Collapsed;
            }
            else
            {
                spAddress.Visibility = Visibility.Visible;
            }
        }

        private void RefreshOrderDisplay()
        {
            lbSprockets.ItemsSource = null;
            lbSprockets.ItemsSource = order.Items;

            lblTotal.Content = "Total Price: " + order.TotalPrice.ToString("C");
        }

        private void UpdateOrderCustomerInformation()
        {
            order.CustomerName = txbCustomerName.Text;

            if (chkLocalPickup.IsChecked == true)
            {
                order.Address = null;
            }
            else
            {
                order.Address = new Address(
                    txbStreet.Text,
                    txbCity.Text,
                    txbState.Text,
                    txbZip.Text);
            }
        }

        private string BuildOrderFileText()
        {
            StringBuilder builder = new StringBuilder();

            builder.AppendLine(order.ToString());
            builder.AppendLine();

            foreach (Sprocket sprocket in order.Items)
            {
                builder.AppendLine(sprocket.ToString());
            }

            return builder.ToString();
        }
    }
}