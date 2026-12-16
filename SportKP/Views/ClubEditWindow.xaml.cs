using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;

namespace SportKP.Views
{
    public partial class ClubEditWindow : Window
    {
        private readonly ClubRepository _repo = new();
        private readonly Club? _club;

        public bool IsSaved { get; private set; } = false;

        public ClubEditWindow(Club? club)
        {
            InitializeComponent();
            _club = club;

            if(_club != null)
            {
                Title = "Редактирование клуба";
                LoadData();
            }
            else
            {
                Title = "Добавление клуба";
            }
        }

        private void LoadData()
        {
            NameBox.Text = _club!.name;
            FoundingDatePicker.SelectedDate = _club.founding_date;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Название клуба обязательно для заполнения.");
                return;
            }

            try
            {
                var name = NameBox.Text.Trim();
                var foundingDate = FoundingDatePicker.SelectedDate;

                if (_club == null)
                {
                    await _repo.CreateAsync(name, foundingDate);
                }
                else
                {

                    await _repo.UpdateAsync(_club.club_id, name, foundingDate);

                    _club.name = name;
                    _club.founding_date = foundingDate;
                }
                IsSaved = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}