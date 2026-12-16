using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace SportKP.Views
{
    public partial class TrainingsView : UserControl
    {
        private readonly TrainingRepository _repo = new();
        private readonly User _user;
        private List<Training> _schedule = new();

        public TrainingsView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            if (_user.role == "organizer")
            {
                MainContent.Visibility = Visibility.Collapsed;
                AccessDeniedText.Visibility = Visibility.Visible;
                return;
            }

            if (_user.role == "athlete")
            {
                AthleteActionPanel.Visibility = Visibility.Visible;
                ParticipantsPanel.Visibility = Visibility.Collapsed;
            }
            else if (_user.role == "coach" || _user.role == "admin")
            {
                AthleteActionPanel.Visibility = Visibility.Collapsed;
                ParticipantsPanel.Visibility = Visibility.Visible;
                BtnEdit.Visibility = Visibility.Visible;
                BtnAdd.Visibility = Visibility.Visible;
                BtnDelete.Visibility = Visibility.Visible;
            }

            try
            {
                _schedule = await _repo.GetScheduleAsync(_user);
                ScheduleGrid.ItemsSource = _schedule;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренировок: {ex.Message}");
            }
        }

        private async void ScheduleGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not Training selected) return;

            if (_user.role == "athlete")
            {
                BtnToggleParticipation.Content = selected.ActionButtonText;
                BtnToggleParticipation.Background = selected.is_participating
                    ? Brushes.IndianRed
                    : new SolidColorBrush(Color.FromRgb(0x5B, 0x6C, 0xFF));
            }

            if (_user.role == "coach" || _user.role == "admin")
            {
                try
                {
                    var participants = await _repo.GetParticipantsAsync(selected.training_id);
                    ParticipantsGrid.ItemsSource = participants;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки состава: {ex.Message}");
                }
            }
        }

        private async void BtnToggleParticipation_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not Training selected) return;
            if (!_user.athlete_id.HasValue) return;

            try
            {
                bool currentlyParticipating = selected.is_participating;

                await _repo.ToggleParticipationAsync(selected.training_id, _user.athlete_id.Value, currentlyParticipating);
                selected.is_participating = !currentlyParticipating;

                BtnToggleParticipation.Content = selected.ActionButtonText;
                BtnToggleParticipation.Background = selected.is_participating
                    ? Brushes.IndianRed
                    : new SolidColorBrush(Color.FromRgb(0x5B, 0x6C, 0xFF));
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка записи: {ex.Message}");
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not Training selected) return;

            if (!selected.CanEdit)
            {
                MessageBox.Show("Нельзя редактировать тренировку, которая уже прошла.");
                return;
            }

            var editWindow = new TrainingEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editWindow = new TrainingEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved) 
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (ScheduleGrid.SelectedItem is not Training selected) return;

            if (!selected.CanEdit) 
            {
                MessageBox.Show("Нельзя удалить тренировку, которая уже прошла.",
                    "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить тренировку «{selected.sport_name}» от {selected.DateDisplay}?\n\n" +
                "Все записи об участии спортсменов в этой тренировке также будут удалены.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.training_id);

                _schedule.Remove(selected);
                ScheduleGrid.ItemsSource = null;
                ScheduleGrid.ItemsSource = _schedule;

                MessageBox.Show("Тренировка успешно удалена.");
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23503" || pgEx.SqlState == "23001")
            {
                MessageBox.Show(
                    "Нельзя удалить тренировку, так как на неё ссылаются другие данные.",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}