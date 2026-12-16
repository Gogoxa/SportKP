using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Input;

namespace SportKP.Views
{
    public partial class TrainingEditWindow : Window
    {
        private readonly TrainingRepository _repo = new();
        private readonly SportRepository _sportRepo = new();
        private readonly CoachRepository _coachRepo = new();
        private readonly AthleteRepository _athleteRepo = new();

        private readonly Training? _training;

        private List<Athlete> _allAthletes = new();
        private List<Athlete> _selectedAthletes = new();

        public bool IsSaved { get; private set; } = false;

        public TrainingEditWindow(Training? training)
        {
            InitializeComponent();
            _training = training;
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                SportBox.ItemsSource = await _sportRepo.GetAllAsync();
                CoachBox.ItemsSource = await _coachRepo.GetAllAsync();
                _allAthletes = await _athleteRepo.GetAllAsync();

                AvailableAthletesList.ItemsSource = _allAthletes;

                if(_training != null)
                {
                    Title = "Редактирование тренировки";
                    SportBox.SelectedValue = _training.sport_id;
                    CoachBox.SelectedValue = _training.coach_id;

                    DatePicker.SelectedDate = _training.training_date.Date;
                    HoursBox.Text = _training.training_date.Hour.ToString();
                    MinutesBox.Text = _training.training_date.Minute.ToString();
                    DurationBox.Text = _training.duration_minutes.ToString();

                    var currentParticipants = await _repo.GetParticipantsAsync(_training.training_id);

                    _selectedAthletes = currentParticipants;
                    AvailableAthletesList.ItemsSource = _allAthletes.Except(currentParticipants).ToList();
                    SelectedAthletesList.ItemsSource = _selectedAthletes;
                }
                else
                {
                    Title = "Добавление тренировки";
                    DatePicker.SelectedDate = DateTime.Today;
                    HoursBox.Text = "18";
                    MinutesBox.Text = "00";
                    DurationBox.Text = "60";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void AddParticipant_Click(object sender, EventArgs e)
        {
            if(AvailableAthletesList.SelectedItem is Athlete selected)
            {
                _selectedAthletes.Add(selected);
                _allAthletes.Remove(selected);

                SelectedAthletesList.ItemsSource = null;
                SelectedAthletesList.ItemsSource = _selectedAthletes;
                AvailableAthletesList.ItemsSource = null;
                AvailableAthletesList.ItemsSource = _allAthletes;
            }
        }
        private void RemoveParticipant_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAthletesList.SelectedItem is Athlete selected)
            {
                _allAthletes.Add(selected);
                _selectedAthletes.Remove(selected);

                AvailableAthletesList.ItemsSource = null;
                AvailableAthletesList.ItemsSource = _allAthletes;
                SelectedAthletesList.ItemsSource = null;
                SelectedAthletesList.ItemsSource = _selectedAthletes;
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (SportBox.SelectedValue == null || CoachBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите вид спорта и тренера."); return;
            }
            if (DatePicker.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату."); return;
            }
            if (!int.TryParse(HoursBox.Text, out int hours) || hours < 0 || hours > 23 ||
                !int.TryParse(MinutesBox.Text, out int minutes) || minutes < 0 || minutes > 59)
            {
                MessageBox.Show("Введите корректное время (часы 0-23, минуты 0-59)."); return;
            }
            if (!int.TryParse(DurationBox.Text, out int duration) || duration <= 0)
            {
                MessageBox.Show("Введите корректную длительность."); return;
            }

            try
            {
                var newDate = DatePicker.SelectedDate.Value.Date.AddHours(hours).AddMinutes(minutes);

                if (newDate < DateTime.Now)
                {
                    MessageBox.Show("Нельзя перенести тренировку на прошедшее время.");
                    return;
                }

                int sportId = (int)SportBox.SelectedValue;
                int coachId = (int)CoachBox.SelectedValue;
                var athletesIds = _selectedAthletes.Select(a => a.athlete_id).ToList();

                if (_training == null)
                {
                    foreach (var athleteId in athletesIds)
                    {
                        bool isFree = await _repo.IsAthleteFreeAsync(athleteId, newDate);
                        if (!isFree)
                        {
                            var athlete = _allAthletes.FirstOrDefault(a => a.athlete_id == athleteId);
                            MessageBox.Show($"Спортсмен {athlete?.FullName} уже имеет тренировку на {newDate:dd.MM.yyyy}. Выберите другую дату или исключите его из списка.",
                                "Конфликт расписания", MessageBoxButton.OK, MessageBoxImage.Warning);
                            return;
                        }
                    }
                    int newTrainingId = await _repo.CreateAsync(coachId, sportId, newDate, duration);
                    await _repo.SaveParticipantsAsync(newTrainingId, athletesIds);
                }
                else
                {
                    await _repo.UpdateAsync(_training.training_id, coachId, sportId, newDate, duration);
                    await _repo.SaveParticipantsAsync(_training.training_id, athletesIds); 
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