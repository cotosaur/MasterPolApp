using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace MasterPolApp
{
    public partial class ProductEditWindow : Window
    {
        private MasterPolDbEntities db;
        private int _productId = 0;

        public ProductEditWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadProductTypes();
        }

        public ProductEditWindow(Products product)
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            _productId = product.Id;
            LoadProductTypes();
            LoadProductData(product);
        }

        private void LoadProductTypes()
        {
            try
            {
                var types = db.ProductTypes.ToList();
                cmbProductType.ItemsSource = types;
                if (cmbProductType.Items.Count > 0)
                    cmbProductType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}");
            }
        }

        private void LoadProductData(Products product)
        {
            cmbProductType.SelectedValue = product.TypeId;
            txtName.Text = product.Name;
            txtPrice.Text = product.Price?.ToString() ?? "";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование продукции", "Внимание");
                return;
            }

            decimal price = 0;
            if (!string.IsNullOrWhiteSpace(txtPrice.Text))
                decimal.TryParse(txtPrice.Text, out price);

            try
            {
                Products product;
                if (_productId == 0)
                {
                    product = new Products();
                    db.Products.Add(product);
                }
                else
                {
                    product = db.Products.FirstOrDefault(p => p.Id == _productId);
                    if (product == null) return;
                }

                product.TypeId = (int)cmbProductType.SelectedValue;
                product.Name = txtName.Text.Trim();
                product.Price = price;

                db.SaveChanges();
                MessageBox.Show("Сохранено", "Успех");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        private void OnlyNumbers_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9.,]");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}