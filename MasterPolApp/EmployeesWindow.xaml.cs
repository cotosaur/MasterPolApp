using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class EmployeesWindow : Window
    {
        private MasterPolDbEntities db;

        public class EmployeeViewModel
        {
            public int Id { get; set; }
            public string FullName { get; set; }
            public string Position { get; set; }
            public string Phone { get; set; }
            public string Email { get; set; }
        }

        public EmployeesWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            try
            {
                // Проверяем, есть ли таблица Employees
                // Если нет, используем Users
                var employees = db.Users
                    .Select(u => new EmployeeViewModel
                    {
                        Id = u.Id,
                        FullName = u.Login ?? $"Пользователь {u.Id}", // временно используем Login
                        Position = u.RoleName,
                        Phone = "",
                        Email = u.Login
                    })
                    .ToList();

                dgEmployees.ItemsSource = employees;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}");

                // Если таблицы Users нет, показываем пустой список
                dgEmployees.ItemsSource = null;
            }
        }
    }
}