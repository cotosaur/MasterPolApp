using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class ProductionWindow : Window
    {
        private MasterPolDbEntities db;

        public ProductionWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadOrders();
        }

        private void LoadOrders()
        {
            try
            {
                var orders = db.Orders
                    .Select(o => new
                    {
                        o.Id,
                        o.OrderDate,
                        o.Status,
                        PartnerName = o.Partners.Name,
                        Products = string.Join(", ", o.OrderItems.Select(oi => oi.Products.Name))
                    })
                    .ToList();

                dgOrders.ItemsSource = orders;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            LoadOrders();
        }
    }
}