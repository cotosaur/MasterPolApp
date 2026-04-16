using System;
using System.Linq;
using System.Windows;

namespace MasterPolApp
{
    public partial class MainWindow : Window
    {
        private MasterPolDbEntities db;

        public MainWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginTextBox.Text;
            string password = PasswordTextBox.Password;

            try
            {
                var user = db.Users.FirstOrDefault(u =>
                    u.Login == login &&
                    u.Password == password &&
                    u.IsActive == true);

                if (user != null)
                {
                    if (user.RoleName == "Менеджер")
                    {
                        // Задание 4 - только партнёры
                        ManagerPanel window = new ManagerPanel();
                        window.Show();
                        this.Close();
                    }
                    else if (user.RoleName == "Администратор")
                    {
                        // Задание 5 - полный доступ
                        AdminPanel window = new AdminPanel();
                        window.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Неизвестная роль пользователя");
                    }
                }
                else
                {
                    LoginStatusTextBlock.Text = "Неверный логин или пароль";
                    LoginStatusTextBlock.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                LoginStatusTextBlock.Text = $"Ошибка БД: {ex.Message}";
                LoginStatusTextBlock.Visibility = Visibility.Visible;
            }
        }
    }
}