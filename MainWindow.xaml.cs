using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Panla_anD
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
   
        {
            // ObservableCollection to bind to DataGrid
            public ObservableCollection<OrderItem> Orders { get; set; } = new ObservableCollection<OrderItem>();

            public MainWindow()
            {
                InitializeComponent();
                InitializeDataGrid();
            }

            private void InitializeDataGrid()
            {
                // Bind the DataGrid to our Orders collection
                dataGrid.ItemsSource = Orders;
            }

            private void btnSave_Click(object sender, RoutedEventArgs e)
            {
                // Validate input
                if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                    string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                    comboBoxCoffee.SelectedItem == null)
                {
                    MessageBox.Show("Please fill in all required fields!", "Validation Error",
                        MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                // Create new order item
                var newOrder = new OrderItem
                {
                    FullName = txtFullName.Text.Trim(),
                    ContactNumber = txtContactNumber.Text.Trim(),
                    CoffeeSelected = ((ComboBoxItem)comboBoxCoffee.SelectedItem).Content.ToString(),
                  //  Price = txtPrice.Text.Trim()
                };

                // Add to collection (this will automatically update DataGrid)
                Orders.Add(newOrder);

                // Clear form
                ClearForm();

                // Show success message
                MessageBox.Show("Order saved successfully!", "Success",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }

            private void comboBoxCoffee_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                // Automatically update price when coffee selection changes
                UpdatePrice();
            }

            private void UpdatePrice()
            {
                if (comboBoxCoffee.SelectedItem != null)
                {
                    string selectedCoffee = ((ComboBoxItem)comboBoxCoffee.SelectedItem).Content.ToString();
                   // txtPrice.Text = GetPriceFromCoffee(selectedCoffee);
                }
            }

            private string GetPriceFromCoffee(string coffeeItem)
            {
                return coffeeItem.Split(" - ")[1]; // Extract price after " - "
            }

            private void ClearForm()
            {
                txtFullName.Text = "";
                txtContactNumber.Text = "";
                comboBoxCoffee.SelectedIndex = 0;
                //txtPrice.Text = "";
            }

            private void dataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
            {
                // Enable delete button when an item is selected
                btnDeleteData.IsEnabled = dataGrid.SelectedItem != null;
            }

            private void btnDeleteData_Click(object sender, RoutedEventArgs e)
            {
                if (dataGrid.SelectedItem != null)
                {
                    var selectedOrder = (OrderItem)dataGrid.SelectedItem;

                    var result = MessageBox.Show($"Are you sure you want to delete the order for {selectedOrder.FullName}?",
                        "Confirm Delete", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result == MessageBoxResult.Yes)
                    {
                        // Remove from collection (automatically updates DataGrid)
                        Orders.Remove(selectedOrder);
                        btnDeleteData.IsEnabled = false;

                        MessageBox.Show("Order deleted successfully!", "Success",
                            MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
        }

        // Data model for orders
        public class OrderItem
        {
            public string FullName { get; set; }
            public string ContactNumber { get; set; }
            public string CoffeeSelected { get; set; }
            public string Price { get; set; }
        }
    }