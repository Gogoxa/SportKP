using Npgsql;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SportKP
{
    /// <summary>
    /// Логика взаимодействия для RegisterWindow.xaml
    /// </summary>
    public partial class RegisterWindow : Window
    {
        private readonly UserRepository _repo = new();
        private readonly ClubRepository _clubRepo = new();
        public RegisterWindow()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadClubsAsync();
        }

        private async Task LoadClubsAsync()
        {
            try
            {
                var clubs = await _clubRepo.GetAllAsync();
                ClubBox.ItemsSource = clubs;
            } 
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки клубов: {ex.Message}");
            }
        }

        private void RoleBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var role = (RoleBox.SelectedItem as ComboBoxItem)?.Tag as string;

            AthleteFields.Visibility = role == "athlete" ? Visibility.Visible : Visibility.Collapsed;
            CoachFields.Visibility = role == "coach" ? Visibility.Visible : Visibility.Collapsed;
            OrganizerFields.Visibility = role == "organizer" ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void Register_Click(object sender, RoutedEventArgs e) {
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

            var role = (RoleBox.SelectedItem as ComboBoxItem)?.Tag as string;
            if (role is null)
            {
                MessageBox.Show("Выберите роль."); return;
            }

            if (role == "athlete")
            {
                if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
                {
                    MessageBox.Show("Заполните фамилию и имя спортсмена."); return;
                }
                if (GenderBox.SelectedItem == null || ClubBox.SelectedValue == null)
                {
                    MessageBox.Show("Выберите пол и клуб."); return;
                }
            }
            else if (role == "coach")
            {
                if (string.IsNullOrWhiteSpace(CoachLastNameBox.Text) || string.IsNullOrWhiteSpace(CoachFirstNameBox.Text))
                {
                    MessageBox.Show("Заполните фамилию и имя тренера."); return;
                }
                if (CategoryBox.SelectedItem == null)
                {
                    MessageBox.Show("Выберите категорию тренера."); return;
                }
            }
            else if (role == "organizer")
            {
                if (string.IsNullOrWhiteSpace(OrgNameBox.Text) || string.IsNullOrWhiteSpace(OrgEmailBox.Text))
                {
                    MessageBox.Show("Заполните название и email организатора."); return;
                }
            }

            if (await _repo.LoginExistsAsync(login))
            {
                MessageBox.Show("Этот логин уже занят. Придумайте другой.");
                return;
            }

            try
            {
                var hashedPassword = PasswordHasher.Hash(password);

                using var conn = new NpgsqlConnection(DbConfig.ConnectionString);
                await conn.OpenAsync();
                using var tx = await conn.BeginTransactionAsync();

                try
                {
                    int? athleteId = null, coachId = null, organizerId = null;

                    if (role == "athlete")
                    {
                        athleteId = await _repo.CreateAthleteAsync(conn, tx,
                            LastNameBox.Text.Trim(),
                            FirstNameBox.Text.Trim(),
                            string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim(),
                            (GenderBox.SelectedItem as ComboBoxItem)!.Tag as string ?? "мужской",
                            (int)ClubBox.SelectedValue);
                    }
                    else if (role == "coach")
                    {
                        coachId = await _repo.CreateCoachAsync(conn, tx,
                            CoachLastNameBox.Text.Trim(),
                            CoachFirstNameBox.Text.Trim(),
                            string.IsNullOrWhiteSpace(CoachMiddleNameBox.Text) ? null : CoachMiddleNameBox.Text.Trim(),
                            (CategoryBox.SelectedItem as ComboBoxItem)!.Tag as string ?? "вторая");
                    }
                    else if (role == "organizer")
                    {
                        organizerId = await _repo.CreateOrganizerAsync(conn, tx,
                            OrgNameBox.Text.Trim(),
                            OrgEmailBox.Text.Trim());
                    }

                    await _repo.CreateAsync(conn, tx, login, hashedPassword, role, athleteId, coachId, organizerId);

                    await tx.CommitAsync();
                }
                catch
                {
                    await tx.RollbackAsync();
                    throw;
                }

                MessageBox.Show("Регистрация прошла успешно! Теперь вы можете войти.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                var loginWin = new LoginWindow();
                loginWin.Show();
                Close();
            }
            catch (Exception ex) 
            { 
                MessageBox.Show($"Ошибка регистрации: {ex.Message}");
            }
        }

        private void GoToLogin_Click(object sender, RoutedEventArgs e) {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
    }
}
