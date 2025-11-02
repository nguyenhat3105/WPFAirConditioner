using AirCon.BLL.Services;
using AirCon.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AirCon_Test
{
    /// <summary>
    /// Interaction logic for DetailWindow.xaml
    /// </summary>
    public partial class DetailWindow : Window
    {
        private AirConService airConService = new AirConService();
        private SupplierService supplierService = new SupplierService();

        public AirConditioner EditAirCon { get; set; } = null;
        public DetailWindow()
        {
            InitializeComponent();
            
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            AirConditioner x = new AirConditioner();
            x.AirConditionerId = int.Parse(AirConditionerIdTextBox.Text);
            x.AirConditionerName = AirConditionerNameTextBox.Text;
            x.Warranty = WarrantyTextBox.Text;
            x.SoundPressureLevel = SoundPressureLevelTextBox.Text;
            x.FeatureFunction = FeatureFunctionTextBox.Text;
            x.Quantity = int.Parse(QuantityTextBox.Text);
            x.DollarPrice = double.Parse(DollarPriceTextBox.Text);
            x.SupplierId = SupplierIdComboBox.SelectedValue.ToString();

            if(EditAirCon != null)
            {
                airConService.update(x);
            }
            else
                airConService.create(x);

            this.Close();


        }

        private void FillCombox()
        {
       
            SupplierIdComboBox.ItemsSource = supplierService.getAll();
            SupplierIdComboBox.DisplayMemberPath = "SupplierName";
            SupplierIdComboBox.SelectedValuePath = "SupplierId";
        }

        private void FillElements(AirConditioner airCon)
        {
            if(airCon == null)
            {
                return;
            }
            AirConditionerIdTextBox.Text = airCon.AirConditionerId.ToString();
            AirConditionerIdTextBox.IsEnabled = false;
            AirConditionerNameTextBox.Text = airCon.AirConditionerName;
            WarrantyTextBox.Text = airCon.Warranty;
            SoundPressureLevelTextBox.Text = airCon.SoundPressureLevel;
            FeatureFunctionTextBox.Text = airCon.FeatureFunction;
            QuantityTextBox.Text = airCon.Quantity.ToString();
            DollarPriceTextBox.Text = airCon.DollarPrice.ToString();
            SupplierIdComboBox.SelectedValue = airCon.SupplierId;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            FillCombox();
            FillElements(EditAirCon);
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
