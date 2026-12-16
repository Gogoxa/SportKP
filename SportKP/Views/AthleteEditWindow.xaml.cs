using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;
using Npgsql;

namespace SportKP.Views
{
    public partial class AthleteEditWindow : Window
    {
        private readonly AthleteRepository _repo = new();
        private readonly ClubRepository _clubRepo = new();
        private readonly Athlete? _athlete;

        public bool IsSaved { get; private set; } = false;

        public AthleteEditWindow(Athlete? athlete)
        {
            InitializeComponent();
            _athlete = athlete;
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var clubs = await _clubRepo.GetAllAsync();
                ClubBox.ItemsSource = clubs;

                if(_athlete != null)
                {
                    Title = "Редактирование спортсмена";
                    LastNameBox.Text = _athlete.last_name;
                    FirstNameBox.Text = _athlete.first_name;
                    MiddleNameBox.Text = _athlete.middle_name;
                    RankBox.Text = _athlete.sport_rank;
                    StartDatePicker.SelectedDate = _athlete.career_start_date;
                    EndDatePicker.SelectedDate = _athlete.career_end_date;

                    foreach (ComboBoxItem item in GenderBox.Items)
                    {
                        if ((string)item.Tag == _athlete.gender) { GenderBox.SelectedItem = item; break; }
                    }

                    ClubBox.SelectedValue = _athlete.club_id;
                }
                else
                {
                    Title = "Добавление спортсмена";
                    StartDatePicker.SelectedDate = DateTime.Today;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны для заполнения.");
                return;
            }
            if (GenderBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите пол.");
                return;
            }
            if (ClubBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите клуб (связь с другой таблицей).");
                return;
            }
            if (StartDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату начала карьеры.");
                return;
            }
            if (EndDatePicker.SelectedDate.HasValue && EndDatePicker.SelectedDate < StartDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата окончания карьеры не может быть раньше даты начала.");
                return;
            }

            try
            {
                var lastName = LastNameBox.Text.Trim();
                var firstName = FirstNameBox.Text.Trim();
                var middleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim();
                var gender = (GenderBox.SelectedItem as ComboBoxItem)?.Tag as string;
                var sportRank = string.IsNullOrWhiteSpace(RankBox.Text) ? null : RankBox.Text.Trim();
                var startDate = StartDatePicker.SelectedDate.Value;
                var endDate = EndDatePicker.SelectedDate;
                var clubId = (int)ClubBox.SelectedValue;

                if (_athlete == null)
                {
                    await _repo.CreateAsync(clubId, lastName, firstName, middleName, gender, sportRank, startDate, endDate);
                }
                else
                {
                    await _repo.UpdateAsync(_athlete.athlete_id, clubId, lastName, firstName, middleName, gender, sportRank, startDate, endDate);

                    _athlete.last_name = LastNameBox.Text.Trim();
                    _athlete.first_name = FirstNameBox.Text.Trim();
                    _athlete.middle_name = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim();
                    _athlete.gender = gender!;
                    _athlete.club_id = clubId;
                    _athlete.club_name = (ClubBox.SelectedItem as Club)?.name;
                    _athlete.sport_rank = string.IsNullOrWhiteSpace(RankBox.Text) ? null : RankBox.Text.Trim();
                    _athlete.career_start_date = StartDatePicker.SelectedDate.Value;
                    _athlete.career_end_date = EndDatePicker.SelectedDate;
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

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}