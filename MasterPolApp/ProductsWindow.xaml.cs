using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class ProductsWindow : Window
    {
        private MasterPolDbEntities db;

        public ProductsWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadProducts();
        }

        private void LoadProducts()
        {
            try
            {
                var products = db.Products
                    .Select(p => new
                    {
                        p.Id,
                        p.Name,
                        p.Price,
                        ProductTypeName = p.ProductTypes.Name
                    })
                    .ToList();

                dgProducts.ItemsSource = products;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }
    }
}