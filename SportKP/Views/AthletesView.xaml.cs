using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class AthletesView : UserControl
    {
        private readonly AthleteRepository _repo = new();
        private readonly User _user;
        private List<Athlete> _all = new();

        public AthletesView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _all = _user.role == "coach" && _user.coach_id.HasValue
                    ? await _repo.GetByCoachAsync(_user.coach_id.Value)
                    : await _repo.GetAllAsync();

                ApplyFilter();

                if (_user.role == "admin")
                {
                    BtnEdit.Visibility = Visibility.Visible;
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Visible;
                    BtnCreateAccount.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки спортсменов: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
            => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();

            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(a =>
                    a.FullName.ToLower().Contains(q)
                    || (a.club_name?.ToLower().Contains(q) ?? false)
                    || (a.sport_rank?.ToLower().Contains(q) ?? false)).ToList();

            AthletesGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }


        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (AthletesGrid.SelectedItem is not Athlete selected) return;
            var editWidnow = new AthleteEditWindow(selected);
            editWidnow.Owner = Window.GetWindow(this);
            editWidnow.ShowDialog();

            if (editWidnow.IsSaved)
            {
                ApplyFilter();
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e) 
        {
            var editWindow = new AthleteEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (AthletesGrid.SelectedItem is not Athlete selected) return;

            string warningMessage = $"Вы уверены, что хотите удалить спортсмена \"{selected.FullName}\"?";

            if (selected.has_account)
            {
                warningMessage += "\n\nВНИМАНИЕ! У этого спортсмена есть привязанный аккаунт. Он также будет удален, и пользователь больше не сможет войти в систему.";
            }

            var result = MessageBox.Show(warningMessage, "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.athlete_id);

                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Спортсмен успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "P0001")
            {
                MessageBox.Show(pgEx.MessageText, "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCreateAccount_Click(object sender, RoutedEventArgs e)
        {
            if (AthletesGrid.SelectedItem is not Athlete selected) return;

            var accWindow = new CreateAccountWindow(selected.athlete_id, "athlete", selected.FullName);

            accWindow.Owner = Window.GetWindow(this);
            accWindow.ShowDialog();

            if (accWindow.IsCreated)
            {
                _ = LoadAsync();
            }
        }

        private void AthletesGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AthletesGrid.SelectedItem is not Athlete selected) return;

            if (_user.role == "admin" && !selected.has_account)
            {
                BtnCreateAccount.Visibility = Visibility.Visible;
            }
            else
            {
                BtnCreateAccount.Visibility = Visibility.Collapsed;
            }
        }
    }
}