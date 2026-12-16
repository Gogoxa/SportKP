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
    public partial class ClubsView : UserControl
    {
        private readonly ClubRepository _repo = new();
        private readonly User _user;
        private List<Club> _all = new();

        public ClubsView(User user)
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
                MessageBox.Show($"Ошибка загрузки клубов: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
            => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();

            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(c => c.name.ToLower().Contains(q)).ToList();

            ClubsGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private async void ClubsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (ClubsGrid.SelectedItem is Club selectedClub)
            {
                try
                {
                    if (selectedClub.Athletes == null || selectedClub.Athletes.Count == 0)
                    {
                        var athletes = await _repo.GetClubAthletesAsync(selectedClub.club_id);

                        System.Diagnostics.Debug.WriteLine($"Загружено спортсменов: {athletes.Count}");

                        selectedClub.Athletes = athletes;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка загрузки спортсменов: {ex.Message}\n\n{ex.StackTrace}");
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (ClubsGrid.SelectedItem is not Club selected) return;

            var editWindow = new ClubEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                ApplyFilter(); 
            }
        }
        private void BtnAdd_Click(object sender, EventArgs e) 
        {
            var editWindow = new ClubEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved) 
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e) 
        {
            if (ClubsGrid.SelectedItem is not Club selected) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить клуб \"{selected.name}\"?",
                "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.club_id);

                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Клуб успешно удален");
            }
            catch(Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23001")
            {
                MessageBox.Show(
                    "Нельзя удалить клуб, так как к нему привязаны спортсмены.",
                    "Ошибка удаления",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}