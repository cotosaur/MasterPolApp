using System.Collections;
using System.Windows;
using System.Windows.Controls;

namespace MasterPolApp
{
    public partial class PartnerSalesHistoryWindow : Window
    {
        public PartnerSalesHistoryWindow()
        {
            InitializeComponent();
        }

        // Установка заголовка окна
        public void SetTitle(string partnerName)
        {
            lblTitle.Text = $"История продаж: {partnerName}";
        }

        // Установка данных в таблицу (принимает IEnumerable)
        public void SetHistoryData(IEnumerable data)
        {
            HistoryDataGrid.ItemsSource = data;
        }

        private void HistoryDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Можно оставить пустым
        }
    }
}