using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using Npgsql;

namespace SportKP.Views
{
    public partial class OrganizerEditWindow : Window
    {
        private readonly OrganizerRepository _repo = new();
        private readonly Organizer? _organizer;

        public bool IsSaved { get; private set; } = false;

        public OrganizerEditWindow(Organizer organizer)
        {
            InitializeComponent();
            _organizer = organizer;

            if(_organizer != null)
            {
                Title = "Редактирование организатора";
                LoadData();
            }
            else
            {
                Title = "Добавление организатора";
            }
        }

        private void LoadData()
        {
            NameBox.Text = _organizer.name;
            EmailBox.Text = _organizer.email;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(EmailBox.Text))
            {
                MessageBox.Show("Заполните название и email.");
                return;
            }
            if (!EmailBox.Text.Contains("@") || !EmailBox.Text.Contains("."))
            {
                MessageBox.Show("Введите корректный email.");
                return;
            }

            try
            {
                var name = NameBox.Text.Trim();
                var email = EmailBox.Text.Trim();

                if(_organizer == null)
                {
                    await _repo.CreateAsync(name, email);
                }
                else 
                {
                    await _repo.UpdateAsync(_organizer.organizer_id, name, email);

                    _organizer.name = name;
                    _organizer.email = email;
                }

                IsSaved = true;
                Close();
            }
            catch (PostgresException pgEx) when (pgEx.SqlState == "P0001")
            {
                MessageBox.Show(pgEx.MessageText, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}