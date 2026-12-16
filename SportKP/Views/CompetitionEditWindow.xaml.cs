using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class CompetitionEditWindow : Window
    {
        private readonly CompetitionRepository _repo = new();
        private readonly SportRepository _sportRepo = new();
        private readonly OrganizerRepository _orgRepo = new();
        private readonly FacilityRepository _facRepo = new(); 
        private readonly Competition? _competition;

        public bool IsSaved { get; private set; } = false;

        public CompetitionEditWindow(Competition? competition)
        {
            InitializeComponent();
            _competition = competition;
            if (_competition != null)
            {
                Title = "Редактирование соревнования";
            }
            else
            {
                Title = "Добавление соревнования";
            }
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                SportBox.ItemsSource = await _sportRepo.GetAllAsync();
                OrganizerBox.ItemsSource = await _orgRepo.GetAllAsync();
                FacilityBox.ItemsSource = await _facRepo.GetAllAsync();

                if (_competition != null)
                {
                    NameBox.Text = _competition.name;
                    SportBox.SelectedValue = _competition.sport_id;
                    OrganizerBox.SelectedValue = _competition.organizer_id;
                    FacilityBox.SelectedValue = _competition.facility_id;
                    StartDatePicker.SelectedDate = _competition.start_date;
                    EndDatePicker.SelectedDate = _competition.end_date;

                    foreach (ComboBoxItem item in LevelBox.Items)
                        if ((string)item.Tag == _competition.level) { LevelBox.SelectedItem = item; break; }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название."); return;
            }
            if (SportBox.SelectedValue == null || OrganizerBox.SelectedValue == null || FacilityBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите вид спорта, организатора и сооружение."); return;
            }
            if (LevelBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите уровень соревнования."); return;
            }
            if (StartDatePicker.SelectedDate == null || EndDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты."); return;
            }
            if (EndDatePicker.SelectedDate < StartDatePicker.SelectedDate)
            {
                MessageBox.Show("Дата окончания не может быть раньше даты начала."); return;
            }

            try
            {
                var name = NameBox.Text.Trim();
                var sportId = (int)SportBox.SelectedValue;
                var orgId = (int)OrganizerBox.SelectedValue;
                var facId = (int)FacilityBox.SelectedValue;
                var level = (LevelBox.SelectedItem as ComboBoxItem)?.Tag as string;
                var startDate = StartDatePicker.SelectedDate.Value;
                var endDate = EndDatePicker.SelectedDate.Value;

                if (_competition == null)
                {
                    await _repo.CreateAsync(sportId, orgId, facId, name, startDate, endDate, level);
                }
                else
                {
                    await _repo.UpdateAsync(_competition.competition_id, sportId, orgId, facId, name, startDate, endDate, level);
                    _competition.name = name;
                    _competition.sport_id = sportId;
                    _competition.organizer_id = orgId;
                    _competition.facility_id = facId;
                    _competition.level = level!;
                    _competition.start_date = startDate;
                    _competition.end_date = endDate;
                    _competition.sport_name = (SportBox.SelectedItem as Sport)?.name ?? "";
                    _competition.organizer_name = (OrganizerBox.SelectedItem as Organizer)?.name ?? "";
                    _competition.facility_name = (FacilityBox.SelectedItem as Facility)?.name ?? "";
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