using AirCon.BLL.Services;
using AirCon.DAL.Models;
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

namespace AirCon_Test
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private AirConService airConService = new AirConService();
        public StaffMember? AuthencationUser { get; set; }
        public MainWindow()
        {
            InitializeComponent();

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FillDataGrid();
            if (AuthencationUser.Role == 2)
            {
                BtnDelete.IsEnabled = false;
                BtnAdd.IsEnabled = false;
                BtnUpdate.IsEnabled = false;
            }
        }
        private void ApplyFilterSearch()
        {
            string searchText = SearchTextBox.Text.ToLower();
            if(string.IsNullOrWhiteSpace(searchText))
            {
                AirConDataGrid.ItemsSource = airConService.getAll();
            }
            else
            {
                var filteredList = airConService.getAll().Where(ac =>
                    ac.AirConditionerId != null && ac.AirConditionerId.ToString().Contains(searchText) ||
                    ac.AirConditionerName != null && ac.AirConditionerName.ToLower().Contains(searchText) ||
                    ac.Warranty != null && ac.Warranty.ToLower().Contains(searchText) ||
                    ac.SoundPressureLevel != null && ac.SoundPressureLevel.ToLower().Contains(searchText) ||
                    ac.FeatureFunction != null && ac.FeatureFunction.ToLower().Contains(searchText) ||
                    ac.Quantity != null && ac.Quantity.ToString().Contains(searchText) ||
                    ac.DollarPrice != null && ac.DollarPrice.ToString().Contains(searchText) ||
                    ac.SupplierId != null && ac.SupplierId.ToLower().Contains(searchText))
                .ToList();
                AirConDataGrid.ItemsSource = filteredList;
            }
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            DetailWindow d = new DetailWindow();
            d.ShowDialog();
            FillDataGrid();
        }

        private void FillDataGrid()
        {
            airConService = new AirConService();
            AirConDataGrid.ItemsSource = null;
            AirConDataGrid.ItemsSource = airConService.getAll();
        }

        private void BtnUpdate_Click_1(object sender, RoutedEventArgs e)
        {
            AirConditioner? select = AirConDataGrid.SelectedItem as AirConditioner;
            if (select != null)
            {
                DetailWindow d = new DetailWindow();
                d.EditAirCon = select;
                d.ShowDialog();
                FillDataGrid();
            }
            else
            {
                MessageBox.Show("Please select an item to update.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            FillDataGrid();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            AirConditioner? select = AirConDataGrid.SelectedItem as AirConditioner;
            if (select != null)
            {
                var result = MessageBox.Show($"Are you sure you want to delete Air Conditioner ID {select.AirConditionerId}?", "Confirm Deletion", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes)
                {
                    airConService.delete(select.AirConditionerId);
                    FillDataGrid();
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete.", "No Selection", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilterSearch();
        }
    }
}