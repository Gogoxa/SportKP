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
    public partial class CoachesView : UserControl
    {
        private readonly CoachRepository _repo = new();
        private readonly User _user;
        private List<Coach> _all = new();

        public CoachesView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _all = await _repo.GetAllAsync();
                ApplyFilter();

                if (_user.role == "admin")
                {
                    BtnEdit.Visibility = Visibility.Visible;
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки тренеров: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(c => c.full_name.ToLower().Contains(q)
                               || c.category.ToLower().Contains(q)).ToList();

            CoachesGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (CoachesGrid.SelectedItem is not Coach selected) return;

            var editWindow = new CoachEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                ApplyFilter(); 
            }
        }

        private void BtnCreateAccount_Click(object sender, RoutedEventArgs e)
        {
            if (CoachesGrid.SelectedItem is not Coach selected) return;

            var accWindow = new CreateAccountWindow(selected.coach_id, "coach", selected.full_name);

            accWindow.Owner = Window.GetWindow(this);
            accWindow.ShowDialog();

            if (accWindow.IsCreated)
            {
                _ = LoadAsync();
            }
        }

        private void OrganizersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CoachesGrid.SelectedItem is not Coach selected) return;

            if (_user.role == "admin" && !selected.has_account)
            {
                BtnCreateAccount.Visibility = Visibility.Visible;
            }
            else
            {
                BtnCreateAccount.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editWindow = new CoachEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (CoachesGrid.SelectedItem is not Coach selected) return;

            string warningMessage = $"Вы уверены, что хотите удалить тренера «{selected.full_name}»?";
            if (selected.has_account)
            {
                warningMessage += "\n\nВНИМАНИЕ! У этого тренера есть привязанный аккаунт. Он также будет удален.";
            }

            var result = MessageBox.Show(warningMessage, "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.coach_id);
                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Тренер успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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
    }
}