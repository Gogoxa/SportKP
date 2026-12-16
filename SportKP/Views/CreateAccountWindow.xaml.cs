using SportKP.Repositories;
using System;
using System.Windows;

namespace SportKP.Views
{
    public partial class CreateAccountWindow : Window
    {
        private readonly UserRepository _userRepo = new();
        private readonly int _profileId;
        private readonly string _role;

        public bool IsCreated { get; private set; } = false;

        public CreateAccountWindow(int profileId, string role, string displayName)
        {
            InitializeComponent();
            _profileId = profileId;
            _role = role;

            TitleText.Text = $"Создание аккаунта для:\n{displayName}";
        }

        private async void Create_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;
            var password2 = PasswordBox2.Password;

            if (string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин."); return;
            }
            if (password.Length < 6)
            {
                MessageBox.Show("Пароль должен содержать минимум 6 символов."); return;
            }
            if (password != password2)
            {
                MessageBox.Show("Пароли не совпадают."); return;
            }

            try
            {
                if (await _userRepo.LoginExistsAsync(login))
                {
                    MessageBox.Show("Этот логин уже занят. Придумайте другой.");
                    return;
                }

                var hash = PasswordHasher.Hash(password);

                int? athleteId = _role == "athlete" ? _profileId : null;
                int? coachId = _role == "coach" ? _profileId : null;
                int? organizerId = _role == "organizer" ? _profileId : null;

                await _userRepo.CreateUserForProfileAsync(login, hash, _role, athleteId, coachId, organizerId);

                MessageBox.Show("Аккаунт успешно создан!");
                IsCreated = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка создания аккаунта: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}