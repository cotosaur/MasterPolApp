using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class WarehouseWindow : Window
    {
        private MasterPolDbEntities db;

        public WarehouseWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadMaterials();
        }

        private void LoadMaterials()
        {
            try
            {
                var materials = db.Materials
                    .Select(m => new
                    {
                        m.Id,
                        m.Name,
                        m.Quantity,
                        m.Price,
                        SupplierName = m.Suppliers.Name
                    })
                    .ToList();

                dgMaterials.ItemsSource = materials;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void SearchTextBox_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            string search = SearchTextBox.Text.ToLower();
            var materials = db.Materials
                .Select(m => new
                {
                    m.Id,
                    m.Name,
                    m.Quantity,
                    m.Price,
                    SupplierName = m.Suppliers.Name
                })
                .ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                materials = materials.Where(m =>
                    m.Name.ToLower().Contains(search) ||
                    m.SupplierName.ToLower().Contains(search)).ToList();
            }

            dgMaterials.ItemsSource = materials;
        }
    }
}