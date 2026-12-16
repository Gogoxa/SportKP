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
    /// Логика взаимодействия для LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserRepository _repo = new();
        public LoginWindow()
        {
            InitializeComponent();
        }

        private async void Login_Click(object sender, RoutedEventArgs e)
        {
            var login = LoginBox.Text.Trim();
            var password = PasswordBox.Password;

            if(string.IsNullOrWhiteSpace(login))
            {
                MessageBox.Show("Введите логин.");
                return;
            }
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Введите пароль.");
                return;
            }

            try
            {
                DbConfig.ResetToBase();
                var user = await _repo.GetByLoginAsync(login);
                if (user is null)
                {
                    MessageBox.Show("Неверный логин.");
                    return;
                }

                if (!PasswordHasher.Verify(password, user.password))
                {
                    MessageBox.Show("Неверный пароль.");
                    return;
                }

                int? profileId = user.role switch
                {
                    "athlete" => user.athlete_id,
                    "coach" => user.coach_id,
                    "organizer" => user.organizer_id,
                    _ => null 
                };

                DbConfig.SetRole(user.role, profileId);

                var main = new MainWindow(user);
                main.Show();
                Close();
            }
            catch (Exception ex) 
            {
                MessageBox.Show($"Ошибка входа: {ex.Message}");
            }
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            var register = new RegisterWindow();
            register.Show();
            this.Close();
        }
    }
}
