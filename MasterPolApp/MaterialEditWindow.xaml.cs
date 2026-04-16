using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Input;

namespace MasterPolApp
{
    public partial class MaterialEditWindow : Window
    {
        private MasterPolDbEntities db;
        private int _materialId = 0;

        public MaterialEditWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadSuppliers();
        }

        public MaterialEditWindow(Materials material)
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            _materialId = material.Id;
            LoadSuppliers();
            LoadMaterialData(material);
        }

        private void LoadSuppliers()
        {
            try
            {
                var suppliers = db.Suppliers.ToList();
                cmbSupplier.ItemsSource = suppliers;
                if (cmbSupplier.Items.Count > 0)
                    cmbSupplier.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки поставщиков: {ex.Message}");
            }
        }

        private void LoadMaterialData(Materials material)
        {
            cmbSupplier.SelectedValue = material.SupplierId;
            txtName.Text = material.Name;
            txtQuantity.Text = material.Quantity?.ToString() ?? "";
            txtPrice.Text = material.Price?.ToString() ?? "";
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите наименование материала", "Внимание");
                return;
            }

            int quantity = 0;
            decimal price = 0;
            int.TryParse(txtQuantity.Text, out quantity);
            decimal.TryParse(txtPrice.Text, out price);

            try
            {
                Materials material;
                if (_materialId == 0)
                {
                    material = new Materials();
                    db.Materials.Add(material);
                }
                else
                {
                    material = db.Materials.FirstOrDefault(m => m.Id == _materialId);
                    if (material == null) return;
                }

                material.SupplierId = (int)cmbSupplier.SelectedValue;
                material.Name = txtName.Text.Trim();
                material.Quantity = quantity;
                material.Price = price;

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