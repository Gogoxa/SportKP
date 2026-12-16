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
    public partial class FacilitiesView : UserControl
    {
        private readonly FacilityRepository _repo = new();
        private readonly User _user;
        private List<Facility> _all = new();

        public FacilitiesView(User user)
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
                MessageBox.Show($"Ошибка загрузки сооружений: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(f => f.name.ToLower().Contains(q)
                               || f.city.ToLower().Contains(q)
                               || f.TypeDisplay.ToLower().Contains(q)).ToList();

            FacilitiesGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (FacilitiesGrid.SelectedItem is not Facility selected) return;

            var editWindow = new FacilityEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                ApplyFilter();
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e)
        {
            var editWindow = new FacilityEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved) 
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (FacilitiesGrid.SelectedItem is not Facility selected) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сооружение «{selected.name}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.facility_id, selected.TypeDisplay);

                _all.Remove(selected);
                ApplyFilter();
                MessageBox.Show("Сооружение успешно удалено.");
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23503" || pgEx.SqlState == "23001")
            {
                MessageBox.Show(
                    "Нельзя удалить сооружение, так как на нем проводятся соревнования или тренировки.",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}