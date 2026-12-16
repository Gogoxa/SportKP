using Npgsql;
using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class CoachEditWindow : Window
    {
        private readonly CoachRepository _repo = new();
        private readonly Coach? _coach;

        public bool IsSaved { get; private set; } = false;

        public CoachEditWindow(Coach? coach)
        {
            InitializeComponent();
            _coach = coach;
            
            if(_coach != null)
            {
                Title = "Редактирование тренера";
                LoadData();
            }
            else
            {
                StartDatePicker.SelectedDate = DateTime.Today;
                Title = "Добавление тренера";
            }
        }

        private void LoadData()
        {
            LastNameBox.Text = _coach.last_name;
            FirstNameBox.Text = _coach.first_name;
            MiddleNameBox.Text = _coach.middle_name;
            StartDatePicker.SelectedDate = _coach.employment_start_date;

            foreach (ComboBoxItem item in CategoryBox.Items)
                if ((string)item.Tag == _coach.category) { CategoryBox.SelectedItem = item; break; }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LastNameBox.Text) || string.IsNullOrWhiteSpace(FirstNameBox.Text))
            {
                MessageBox.Show("Фамилия и Имя обязательны.");
                return;
            }
            if (CategoryBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите категорию.");
                return;
            }
            if (StartDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Укажите дату начала работы.");
                return;
            }

            try
            {
                var lastName = LastNameBox.Text.Trim();
                var firstName = FirstNameBox.Text.Trim();
                var middleName = string.IsNullOrWhiteSpace(MiddleNameBox.Text) ? null : MiddleNameBox.Text.Trim();
                var category = (CategoryBox.SelectedItem as ComboBoxItem)?.Tag as string;
                var startDate = StartDatePicker.SelectedDate.Value;

                if(_coach == null)
                {
                    await _repo.CreateAsync(lastName, firstName, middleName, category, startDate);
                }
                else
                {
                    await _repo.UpdateAsync(_coach.coach_id, lastName, firstName, middleName, category!, startDate);

                    _coach.last_name = lastName;
                    _coach.first_name = firstName;
                    _coach.middle_name = middleName;
                    _coach.category = category!;
                    _coach.employment_start_date = startDate;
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