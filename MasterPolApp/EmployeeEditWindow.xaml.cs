using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class EmployeeEditWindow : Window
    {
        private MasterPolDbEntities db;
        private int _employeeId = 0;

        public EmployeeEditWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadRoles();
        }

        public EmployeeEditWindow(Users employee)
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            _employeeId = employee.Id;
            LoadRoles();
            LoadEmployeeData(employee);
        }

        private void LoadRoles()
        {
            cmbPosition.Items.Clear();
            cmbPosition.Items.Add("Менеджер");
            cmbPosition.Items.Add("Администратор");
            cmbPosition.Items.Add("Аналитик");
            cmbPosition.Items.Add("Мастер производства");
            cmbPosition.Items.Add("Кладовщик");
            if (cmbPosition.Items.Count > 0)
                cmbPosition.SelectedIndex = 0;
        }

        private void LoadEmployeeData(Users employee)
        {
            txtLogin.Text = employee.Login;
            cmbPosition.SelectedItem = employee.RoleName;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text))
            {
                MessageBox.Show("Введите логин сотрудника", "Внимание");
                return;
            }

            string position = cmbPosition.SelectedItem?.ToString() ?? "Менеджер";

            try
            {
                Users employee;
                if (_employeeId == 0)
                {
                    if (db.Users.Any(u => u.Login == txtLogin.Text.Trim()))
                    {
                        MessageBox.Show("Пользователь с таким логином уже существует", "Внимание");
                        return;
                    }
                    employee = new Users();
                    employee.Login = txtLogin.Text.Trim();
                    employee.Password = "123";
                    employee.IsActive = true;
                    employee.CreatedAt = DateTime.Now;
                    db.Users.Add(employee);
                }
                else
                {
                    employee = db.Users.FirstOrDefault(u => u.Id == _employeeId);
                    if (employee == null) return;
                    employee.Login = txtLogin.Text.Trim();
                }

                employee.RoleName = position;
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
    }
}