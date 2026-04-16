using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace MasterPolApp
{
    public partial class AdminPanel : Window
    {
        private MasterPolDbEntities db;
        private string currentModule = "Partners";
        private List<PartnerViewModel> allPartners;
        private List<ProductViewModel> allProducts;
        private List<MaterialViewModel> allMaterials;
        private List<OrderViewModel> allOrders;
        private List<EmployeeViewModel> allEmployees;

        // Модели для отображения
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

        public class ProductViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public decimal? Price { get; set; }
            public string ProductTypeName { get; set; }
        }

        public class MaterialViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int? Quantity { get; set; }
            public decimal? Price { get; set; }
            public string SupplierName { get; set; }
        }

        public class OrderViewModel
        {
            public int Id { get; set; }
            public string PartnerName { get; set; }
            public DateTime? OrderDate { get; set; }
            public string Status { get; set; }
            public string Products { get; set; }
        }

        public class EmployeeViewModel
        {
            public int Id { get; set; }
            public string Login { get; set; }
            public string RoleName { get; set; }
        }

        public AdminPanel()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            lblUserInfo.Text = $"Администратор | {DateTime.Now:dd.MM.yyyy}";
            LoadPartners();
            SetupColumnsForPartners();
            UpdateButtonsVisibility();
        }

        private void UpdateButtonsVisibility()
        {
            bool isPartners = (currentModule == "Partners");
            bool isProducts = (currentModule == "Products");
            bool isWarehouse = (currentModule == "Warehouse");
            bool isProduction = (currentModule == "Production");
            bool isEmployees = (currentModule == "Employees");

            btnHistory.Visibility = isPartners ? Visibility.Visible : Visibility.Collapsed;
            btnAdd.Visibility = !isProduction ? Visibility.Visible : Visibility.Collapsed;

            bool canEditDelete = isPartners || isProducts || isWarehouse || isEmployees;
            btnEdit.Visibility = canEditDelete ? Visibility.Visible : Visibility.Collapsed;
            btnDelete.Visibility = canEditDelete ? Visibility.Visible : Visibility.Collapsed;
        }

        // ================================================
        // ЗАГРУЗКА ДАННЫХ (С ОБНОВЛЕНИЕМ)
        // ================================================

        private void RefreshCurrentModule()
        {
            if (currentModule == "Partners") LoadPartners();
            else if (currentModule == "Products") LoadProducts();
            else if (currentModule == "Warehouse") LoadMaterials();
            else if (currentModule == "Production") LoadOrders();
            else if (currentModule == "Employees") LoadEmployees();
        }

        private void LoadPartners()
        {
            try
            {
                // Обновляем контекст для свежих данных
                db.Dispose();
                db = new MasterPolDbEntities();

                allPartners = db.Partners
                    .Select(p => new PartnerViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Phone = p.Phone,
                        Email = p.Email,
                        INN = p.INN,
                        Rating = p.Rating,
                        PartnerTypeName = p.PartnerTypes.Name
                    }).ToList();
                MainDataGrid.ItemsSource = allPartners;
                MainDataGrid.Items.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadProducts()
        {
            try
            {
                db.Dispose();
                db = new MasterPolDbEntities();

                allProducts = db.Products
                    .Select(p => new ProductViewModel
                    {
                        Id = p.Id,
                        Name = p.Name,
                        Price = p.Price,
                        ProductTypeName = p.ProductTypes.Name
                    }).ToList();
                MainDataGrid.ItemsSource = allProducts;
                MainDataGrid.Items.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadMaterials()
        {
            try
            {
                db.Dispose();
                db = new MasterPolDbEntities();

                allMaterials = db.Materials
                    .Select(m => new MaterialViewModel
                    {
                        Id = m.Id,
                        Name = m.Name,
                        Quantity = m.Quantity,
                        Price = m.Price,
                        SupplierName = m.Suppliers.Name
                    }).ToList();
                MainDataGrid.ItemsSource = allMaterials;
                MainDataGrid.Items.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadOrders()
        {
            try
            {
                db.Dispose();
                db = new MasterPolDbEntities();

                allOrders = db.Orders
                    .Select(o => new OrderViewModel
                    {
                        Id = o.Id,
                        PartnerName = o.Partners.Name,
                        OrderDate = o.OrderDate,
                        Status = o.Status,
                        Products = string.Join(", ", o.OrderItems.Select(oi => oi.Products.Name))
                    }).ToList();
                MainDataGrid.ItemsSource = allOrders;
                MainDataGrid.Items.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private void LoadEmployees()
        {
            try
            {
                db.Dispose();
                db = new MasterPolDbEntities();

                allEmployees = db.Users
                    .Select(u => new EmployeeViewModel
                    {
                        Id = u.Id,
                        Login = u.Login,
                        RoleName = u.RoleName
                    }).ToList();
                MainDataGrid.ItemsSource = allEmployees;
                MainDataGrid.Items.Refresh();
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        // ================================================
        // НАСТРОЙКА КОЛОНОК
        // ================================================

        private void SetupColumnsForPartners()
        {
            MainDataGrid.Columns.Clear();
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("Id"), Width = 60 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Тип", Binding = new System.Windows.Data.Binding("PartnerTypeName"), Width = 140 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Название", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ИНН", Binding = new System.Windows.Data.Binding("INN"), Width = 140 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Телефон", Binding = new System.Windows.Data.Binding("Phone"), Width = 140 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Email", Binding = new System.Windows.Data.Binding("Email"), Width = 180 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Рейтинг", Binding = new System.Windows.Data.Binding("Rating"), Width = 90 });
        }

        private void SetupColumnsForProducts()
        {
            MainDataGrid.Columns.Clear();
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("Id"), Width = 60 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Наименование", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Тип", Binding = new System.Windows.Data.Binding("ProductTypeName"), Width = 150 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new System.Windows.Data.Binding("Price"), Width = 120 });
        }

        private void SetupColumnsForMaterials()
        {
            MainDataGrid.Columns.Clear();
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("Id"), Width = 60 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Наименование", Binding = new System.Windows.Data.Binding("Name"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Поставщик", Binding = new System.Windows.Data.Binding("SupplierName"), Width = 200 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Количество", Binding = new System.Windows.Data.Binding("Quantity"), Width = 100 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Цена", Binding = new System.Windows.Data.Binding("Price"), Width = 120 });
        }

        private void SetupColumnsForOrders()
        {
            MainDataGrid.Columns.Clear();
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "№ заказа", Binding = new System.Windows.Data.Binding("Id"), Width = 80 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Партнёр", Binding = new System.Windows.Data.Binding("PartnerName"), Width = 200 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Дата", Binding = new System.Windows.Data.Binding("OrderDate"), Width = 120 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Статус", Binding = new System.Windows.Data.Binding("Status"), Width = 150 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Продукты", Binding = new System.Windows.Data.Binding("Products"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        }

        private void SetupColumnsForEmployees()
        {
            MainDataGrid.Columns.Clear();
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "ID", Binding = new System.Windows.Data.Binding("Id"), Width = 60 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Логин", Binding = new System.Windows.Data.Binding("Login"), Width = 200 });
            MainDataGrid.Columns.Add(new DataGridTextColumn { Header = "Роль", Binding = new System.Windows.Data.Binding("RoleName"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        }

        // ================================================
        // НАВИГАЦИЯ
        // ================================================

        private void Partners_Click(object sender, RoutedEventArgs e)
        {
            currentModule = "Partners";
            SetupColumnsForPartners();
            LoadPartners();
            UpdateButtonsVisibility();
            SearchTextBox.Text = "";
        }

        private void Products_Click(object sender, RoutedEventArgs e)
        {
            currentModule = "Products";
            SetupColumnsForProducts();
            LoadProducts();
            UpdateButtonsVisibility();
            SearchTextBox.Text = "";
        }

        private void Warehouse_Click(object sender, RoutedEventArgs e)
        {
            currentModule = "Warehouse";
            SetupColumnsForMaterials();
            LoadMaterials();
            UpdateButtonsVisibility();
            SearchTextBox.Text = "";
        }

        private void Production_Click(object sender, RoutedEventArgs e)
        {
            currentModule = "Production";
            SetupColumnsForOrders();
            LoadOrders();
            UpdateButtonsVisibility();
            SearchTextBox.Text = "";
        }

        private void Employees_Click(object sender, RoutedEventArgs e)
        {
            currentModule = "Employees";
            SetupColumnsForEmployees();
            LoadEmployees();
            UpdateButtonsVisibility();
            SearchTextBox.Text = "";
        }

        // ================================================
        // ДЕЙСТВИЯ С ДАННЫМИ
        // ================================================

        private object GetSelectedItem()
        {
            if (MainDataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись", "Внимание");
                return null;
            }
            return MainDataGrid.SelectedItem;
        }

        private int GetSelectedId()
        {
            if (MainDataGrid.SelectedItem == null) return -1;

            var item = MainDataGrid.SelectedItem;
            var property = item.GetType().GetProperty("Id");
            if (property != null)
                return (int)property.GetValue(item);
            return -1;
        }

        private string GetSelectedName()
        {
            if (MainDataGrid.SelectedItem == null) return "";

            var item = MainDataGrid.SelectedItem;
            var property = item.GetType().GetProperty("Name") ??
                          item.GetType().GetProperty("Login");
            if (property != null)
                return property.GetValue(item)?.ToString() ?? "";
            return "";
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (currentModule == "Partners")
            {
                PartnerEditWindow window = new PartnerEditWindow();
                if (window.ShowDialog() == true) LoadPartners();
            }
            else if (currentModule == "Products")
            {
                ProductEditWindow window = new ProductEditWindow();
                if (window.ShowDialog() == true) LoadProducts();
            }
            else if (currentModule == "Warehouse")
            {
                MaterialEditWindow window = new MaterialEditWindow();
                if (window.ShowDialog() == true) LoadMaterials();
            }
            else if (currentModule == "Employees")
            {
                EmployeeEditWindow window = new EmployeeEditWindow();
                if (window.ShowDialog() == true) LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, RoutedEventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            if (currentModule == "Partners")
            {
                var partner = db.Partners.FirstOrDefault(p => p.Id == id);
                if (partner != null)
                {
                    PartnerEditWindow window = new PartnerEditWindow(partner);
                    if (window.ShowDialog() == true) LoadPartners();
                }
            }
            else if (currentModule == "Products")
            {
                var product = db.Products.FirstOrDefault(p => p.Id == id);
                if (product != null)
                {
                    ProductEditWindow window = new ProductEditWindow(product);
                    if (window.ShowDialog() == true) LoadProducts();
                }
            }
            else if (currentModule == "Warehouse")
            {
                var material = db.Materials.FirstOrDefault(m => m.Id == id);
                if (material != null)
                {
                    MaterialEditWindow window = new MaterialEditWindow(material);
                    if (window.ShowDialog() == true) LoadMaterials();
                }
            }
            else if (currentModule == "Employees")
            {
                var employee = db.Users.FirstOrDefault(u => u.Id == id);
                if (employee != null)
                {
                    EmployeeEditWindow window = new EmployeeEditWindow(employee);
                    if (window.ShowDialog() == true) LoadEmployees();
                }
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            string name = GetSelectedName();
            var result = MessageBox.Show($"Удалить \"{name}\"?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                if (currentModule == "Partners")
                {
                    if (db.Orders.Any(o => o.PartnerId == id))
                    {
                        MessageBox.Show("Нельзя удалить партнёра — у него есть заказы", "Внимание");
                        return;
                    }
                    var partner = db.Partners.FirstOrDefault(p => p.Id == id);
                    if (partner != null) db.Partners.Remove(partner);
                }
                else if (currentModule == "Products")
                {
                    var product = db.Products.FirstOrDefault(p => p.Id == id);
                    if (product != null) db.Products.Remove(product);
                }
                else if (currentModule == "Warehouse")
                {
                    var material = db.Materials.FirstOrDefault(m => m.Id == id);
                    if (material != null) db.Materials.Remove(material);
                }
                else if (currentModule == "Employees")
                {
                    var employee = db.Users.FirstOrDefault(u => u.Id == id);
                    if (employee != null) db.Users.Remove(employee);
                }

                db.SaveChanges();
                RefreshCurrentModule();
                MessageBox.Show("Удалено", "Успех");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void btnHistory_Click(object sender, RoutedEventArgs e)
        {
            int id = GetSelectedId();
            if (id == -1) return;

            string name = GetSelectedName();

            var history = db.Orders
                .Where(o => o.PartnerId == id)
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
                MessageBox.Show($"У партнёра \"{name}\" нет истории продаж", "Информация");
                return;
            }

            PartnerSalesHistoryWindow window = new PartnerSalesHistoryWindow();
            window.SetTitle(name);
            window.SetHistoryData(history);
            window.ShowDialog();
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            RefreshCurrentModule();
            MessageBox.Show("Данные обновлены", "Обновление");
        }

        // ================================================
        // ПОИСК И ФИЛЬТРАЦИЯ
        // ================================================

        private void ApplyFilter()
        {
            string searchText = SearchTextBox.Text?.Trim().ToLower();
            if (string.IsNullOrEmpty(searchText) || searchText == "поиск...")
            {
                ResetFilter();
                return;
            }

            if (currentModule == "Partners")
            {
                var filtered = allPartners.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                    (p.INN != null && p.INN.ToString().Contains(searchText)) ||
                    (p.Phone != null && p.Phone.ToString().Contains(searchText)) ||
                    (p.Email != null && p.Email.ToLower().Contains(searchText))
                ).ToList();
                MainDataGrid.ItemsSource = filtered;
            }
            else if (currentModule == "Products")
            {
                var filtered = allProducts.Where(p =>
                    (p.Name != null && p.Name.ToLower().Contains(searchText)) ||
                    (p.ProductTypeName != null && p.ProductTypeName.ToLower().Contains(searchText))
                ).ToList();
                MainDataGrid.ItemsSource = filtered;
            }
            else if (currentModule == "Warehouse")
            {
                var filtered = allMaterials.Where(m =>
                    (m.Name != null && m.Name.ToLower().Contains(searchText)) ||
                    (m.SupplierName != null && m.SupplierName.ToLower().Contains(searchText))
                ).ToList();
                MainDataGrid.ItemsSource = filtered;
            }
            else if (currentModule == "Production")
            {
                var filtered = allOrders.Where(o =>
                    (o.PartnerName != null && o.PartnerName.ToLower().Contains(searchText)) ||
                    (o.Status != null && o.Status.ToLower().Contains(searchText)) ||
                    (o.Products != null && o.Products.ToLower().Contains(searchText))
                ).ToList();
                MainDataGrid.ItemsSource = filtered;
            }
            else if (currentModule == "Employees")
            {
                var filtered = allEmployees.Where(e =>
                    (e.Login != null && e.Login.ToLower().Contains(searchText)) ||
                    (e.RoleName != null && e.RoleName.ToLower().Contains(searchText))
                ).ToList();
                MainDataGrid.ItemsSource = filtered;
            }
        }

        private void ResetFilter()
        {
            if (currentModule == "Partners") MainDataGrid.ItemsSource = allPartners;
            else if (currentModule == "Products") MainDataGrid.ItemsSource = allProducts;
            else if (currentModule == "Warehouse") MainDataGrid.ItemsSource = allMaterials;
            else if (currentModule == "Production") MainDataGrid.ItemsSource = allOrders;
            else if (currentModule == "Employees") MainDataGrid.ItemsSource = allEmployees;
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();
        private void btnClearSearch_Click(object sender, RoutedEventArgs e) { SearchTextBox.Text = ""; ResetFilter(); }
        private void SearchTextBox_GotFocus(object sender, RoutedEventArgs e) { if (SearchTextBox.Text == "поиск...") SearchTextBox.Text = ""; }
        private void SearchTextBox_LostFocus(object sender, RoutedEventArgs e) { if (string.IsNullOrWhiteSpace(SearchTextBox.Text)) SearchTextBox.Text = "поиск..."; }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
    }
}