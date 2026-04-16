using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MasterPolApp
{
    public partial class ManagerPanel : Window
    {
        private MasterPolDbEntities db;
        private List<PartnerViewModel> allPartners;

        public class PartnerViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
            public string INN { get; set; }
            public int? Rating { get; set; }
            public string PartnerTypeName { get; set; }
        }

        public ManagerPanel()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            lblUserInfo.Text = $"Менеджер | {DateTime.Now:dd.MM.yyyy}";
            LoadPartners();
        }

        // Загрузка всех партнёров
        private void LoadPartners()
        {
            try
            {
                var partners = db.Partners
                    .Select(p => new PartnerViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Phone = p.Phone,
                        Email = p.Email,
                        INN = p.INN,
                        Rating = p.Rating,
                        PartnerTypeName = p.PartnerTypes.Name
                    })
                    .ToList();

                allPartners = partners;
                dgPartners.ItemsSource = partners;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}", "Ошибка");
            }
        }

        // Получить выбранного партнёра
        private PartnerViewModel GetSelectedPartner()
        {
            if (dgPartners.SelectedItem == null)
            {
                MessageBox.Show("Выберите партнёра", "Внимание");
                return null;
            }
            return dgPartners.SelectedItem as PartnerViewModel;
        }

        // Добавление партнёра
        private void AddPartner_Click(object sender, RoutedEventArgs e)
        {
            PartnerEditWindow window = new PartnerEditWindow();
            if (window.ShowDialog() == true)
            {
                LoadPartners();
                MessageBox.Show("Партнёр добавлен", "Успех");
            }
        }

        // Редактирование партнёра
        private void EditPartner_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedPartner();
            if (selected == null) return;

            var partner = db.Partners.FirstOrDefault(p => p.Id == selected.Id);
            if (partner != null)
            {
                PartnerEditWindow window = new PartnerEditWindow(partner);
                if (window.ShowDialog() == true)
                {
                    LoadPartners();
                    MessageBox.Show("Данные обновлены", "Успех");
                }
            }
        }

        // Удаление партнёра
        private void DeletePartner_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedPartner();
            if (selected == null) return;

            // Проверка на наличие заказов
            if (db.Orders.Any(o => o.PartnerId == selected.Id))
            {
                MessageBox.Show("Нельзя удалить партнёра — у него есть заказы", "Внимание");
                return;
            }

            var result = MessageBox.Show(
                $"Удалить партнёра \"{selected.Name}\"?",
                "Подтверждение",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                var partner = db.Partners.FirstOrDefault(p => p.Id == selected.Id);
                if (partner != null)
                {
                    db.Partners.Remove(partner);
                    db.SaveChanges();
                    LoadPartners();
                    MessageBox.Show("Партнёр удалён", "Успех");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        // История продаж
        private void History_Click(object sender, RoutedEventArgs e)
        {
            var selected = GetSelectedPartner();
            if (selected == null) return;

            var history = db.Orders
                .Where(o => o.PartnerId == selected.Id)
                .SelectMany(o => o.OrderItems.Select(oi => new
                {
                    Дата = o.OrderDate,
                    Продукт = oi.Products.Name,
                    Количество = oi.Quantity,
                    Цена = oi.Price,
                    Сумма = oi.Quantity * oi.Price
                }))
                .ToList();

            if (history.Count == 0)
            {
                MessageBox.Show($"У партнёра \"{selected.Name}\" нет истории продаж", "Информация");
                return;
            }

            PartnerSalesHistoryWindow window = new PartnerSalesHistoryWindow();
            window.SetTitle(selected.Name);
            window.SetHistoryData(history);
            window.ShowDialog();
        }

        // Обновление списка
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadPartners();
            MessageBox.Show("Список обновлён", "Обновление");
        }

        // Поиск и фильтрация
        private void ApplyFilter()
        {
            string searchText = SearchTextBox.Text?.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText) || searchText == "поиск по названию, инн, телефону...")
            {
                dgPartners.ItemsSource = allPartners;
                return;
            }

            var filtered = allPartners.Where(p =>
                (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                (p.INN != null && p.INN.ToString().Contains(searchText)) ||
                (p.Phone != null && p.Phone.ToString().Contains(searchText)) ||
                (p.Email != null && p.Email.ToLower().Contains(searchText))
            ).ToList();

            dgPartners.ItemsSource = filtered;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilter();
        }

        private void btnClearSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            ApplyFilter();
        }

        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (SearchTextBox.Text == "поиск по названию, инн, телефону...")
                SearchTextBox.Text = "";
        }

        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(SearchTextBox.Text))
                SearchTextBox.Text = "поиск по названию, инн, телефону...";
        }

        // Выход на главный экран
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}