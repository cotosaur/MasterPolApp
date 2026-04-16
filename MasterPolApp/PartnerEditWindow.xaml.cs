using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MasterPolApp
{
    public partial class PartnerEditWindow : Window
    {
        private MasterPolDbEntities db;
        private int _partnerId = 0;

        public PartnerEditWindow()
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            LoadPartnerTypes();
        }

        public PartnerEditWindow(Partners partner)
        {
            InitializeComponent();
            db = new MasterPolDbEntities();
            _partnerId = partner.Id;
            LoadPartnerTypes();
            LoadPartnerData(partner);
        }

        private void LoadPartnerTypes()
        {
            try
            {
                var types = db.PartnerTypes.ToList();
                cmbPartnerType.ItemsSource = types;
                if (cmbPartnerType.Items.Count > 0)
                    cmbPartnerType.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки типов: {ex.Message}");
            }
        }

        private void LoadPartnerData(Partners partner)
        {
            cmbPartnerType.SelectedValue = partner.TypeId;
            NameTextBox.Text = partner.Name;
            InnTextBox.Text = partner.INN;
            PhoneTextBox.Text = partner.Phone;
            EmailTextBox.Text = partner.Email;
            RatingTextBox.Text = partner.Rating.ToString();
        }

        // ================================================
        // ВАЛИДАЦИЯ (без вызова MessageBox)
        // ================================================

        private bool IsValidInn(string inn)
        {
            if (string.IsNullOrWhiteSpace(inn))
                return true;
            Regex innRegex = new Regex(@"^\d{10}$|^\d{12}$");
            return innRegex.IsMatch(inn);
        }

        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return true;
            try
            {
                Regex emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
                return emailRegex.IsMatch(email);
            }
            catch
            {
                return false;
            }
        }

        private bool IsValidPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return true;
            Regex phoneRegex = new Regex(@"^[\d\s\+\(\)-]{10,20}$");
            return phoneRegex.IsMatch(phone);
        }

        private bool IsValidRating(string rating)
        {
            if (string.IsNullOrWhiteSpace(rating))
                return true;
            if (int.TryParse(rating, out int ratingValue))
                return ratingValue >= 0 && ratingValue <= 10;
            return false;
        }

        // ================================================
        // СОХРАНЕНИЕ (ТОЛЬКО ЗДЕСЬ ПОКАЗЫВАЕМ ОШИБКИ)
        // ================================================

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            // Проверка обязательных полей
            if (string.IsNullOrWhiteSpace(NameTextBox.Text))
            {
                MessageBox.Show("Введите название партнёра", "Внимание");
                NameTextBox.Focus();
                return;
            }

            if (cmbPartnerType.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип партнёра", "Внимание");
                cmbPartnerType.Focus();
                return;
            }

            // Валидация ИНН
            if (!IsValidInn(InnTextBox.Text))
            {
                MessageBox.Show("ИНН должен содержать 10 или 12 цифр", "Ошибка валидации");
                InnTextBox.Focus();
                return;
            }

            // Валидация телефона
            if (!IsValidPhone(PhoneTextBox.Text))
            {
                MessageBox.Show("Введите корректный номер телефона", "Ошибка валидации");
                PhoneTextBox.Focus();
                return;
            }

            // Валидация Email
            if (!IsValidEmail(EmailTextBox.Text))
            {
                MessageBox.Show("Введите корректный Email (пример: name@domain.ru)", "Ошибка валидации");
                EmailTextBox.Focus();
                return;
            }

            // Валидация рейтинга
            if (!IsValidRating(RatingTextBox.Text))
            {
                MessageBox.Show("Рейтинг должен быть числом от 0 до 10", "Ошибка валидации");
                RatingTextBox.Focus();
                return;
            }

            try
            {
                Partners partner;
                if (_partnerId == 0)
                {
                    partner = new Partners();
                    db.Partners.Add(partner);
                }
                else
                {
                    partner = db.Partners.FirstOrDefault(p => p.Id == _partnerId);
                    if (partner == null)
                    {
                        MessageBox.Show("Партнёр не найден", "Ошибка");
                        return;
                    }
                }

                partner.TypeId = (int)cmbPartnerType.SelectedValue;
                partner.Name = NameTextBox.Text.Trim();
                partner.INN = InnTextBox.Text.Trim();
                partner.Phone = PhoneTextBox.Text.Trim();
                partner.Email = EmailTextBox.Text.Trim();

                int rating = 0;
                int.TryParse(RatingTextBox.Text, out rating);
                partner.Rating = rating;

                db.SaveChanges();

                MessageBox.Show("Сохранено", "Успех");
                this.DialogResult = true;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}", "Ошибка");
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }

        // Только цифры (без сообщений)
        private void OnlyNumbers_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]");
            e.Handled = regex.IsMatch(e.Text);
        }
    }
}