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
    public partial class ApplicationsView : UserControl
    {
        private readonly ApplicationRepository _repo = new();
        private readonly User _user;
        private List<ApplicationC> _all = new();

        public ApplicationsView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _all = await _repo.GetApplicationsAsync(_user);
                ApplyFilter();

                if (_user.role == "athlete")
                {
                    AthleteInfoPanel.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(a => a.competition_name.ToLower().Contains(q)
                               || a.athlete_name.ToLower().Contains(q)
                               || a.organizer_name.ToLower().Contains(q)).ToList();

            ApplicationsGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private void ApplicationsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ApplicationsGrid.SelectedItem is not ApplicationC selected)
            {
                ActionsPanel.Visibility = Visibility.Collapsed;
                return;
            }

            ActionsPanel.Visibility = Visibility.Visible;

            if (_user.role == "athlete")
            {
                BtnApprove.Visibility = Visibility.Collapsed;
                BtnReject.Visibility = Visibility.Collapsed;
                if (selected.status == "Рассматривается")
                {
                    BtnWithdraw.Visibility = Visibility.Visible;
                }
                else
                {
                    BtnWithdraw.Visibility = Visibility.Collapsed;
                }
            }
            else if (_user.role == "organizer" || _user.role == "admin")
            {
                BtnWithdraw.Visibility = Visibility.Collapsed;

                if (selected.status == "Рассматривается")
                {
                    BtnApprove.Visibility = Visibility.Visible;
                    BtnReject.Visibility = Visibility.Visible;
                }
                else
                {
                    BtnApprove.Visibility = Visibility.Collapsed;
                    BtnReject.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void UpdateGrid()
        {
            var selected = ApplicationsGrid.SelectedItem;

            ApplicationsGrid.ItemsSource = null;
            ApplicationsGrid.ItemsSource = _all; 

            ApplicationsGrid.SelectedItem = selected;

            ApplicationsGrid_SelectionChanged(null, null);
        }

        private async void BtnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationsGrid.SelectedItem is not ApplicationC selected) return;
            try
            {
                await _repo.UpdateStatusAsync(selected.application_id, "Одобрена");
                selected.status = "Одобрена";
                UpdateGrid();

                MessageBox.Show("Заявка одобрена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private async void BtnReject_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationsGrid.SelectedItem is not ApplicationC selected) return;
            try
            {
                await _repo.UpdateStatusAsync(selected.application_id, "Отклонена");
                selected.status = "Отклонена";
                UpdateGrid();

                MessageBox.Show("Заявка отклонена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }

        private async void BtnWithdraw_Click(object sender, RoutedEventArgs e)
        {
            if (ApplicationsGrid.SelectedItem is not ApplicationC selected) return;

            if (selected.status != "Рассматривается")
            {
                MessageBox.Show("Вы не можете отозвать заявку, так как она уже обработана организатором.",
                    "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show("Вы уверены, что хотите отозвать свою заявку?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.application_id);
                _all.Remove(selected);
                await LoadAsync();

                MessageBox.Show("Заявка отозвана.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex) { MessageBox.Show($"Ошибка: {ex.Message}"); }
        }
    }
}