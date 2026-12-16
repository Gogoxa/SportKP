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
    public partial class InventoryView : UserControl
    {
        private readonly InventoryRepository _repo = new();
        private readonly User _user;
        private List<Inventory> _all = new();

        public InventoryView(User user)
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
                MessageBox.Show($"Ошибка загрузки инвентаря: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(i => i.name.ToLower().Contains(q)
                               || i.sport_name.ToLower().Contains(q)
                               || i.material.ToLower().Contains(q)).ToList();

            InventoryGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }


        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (InventoryGrid.SelectedItem is not Inventory selected) return;

            var editWindow = new InventoryEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                ApplyFilter(); 
            }
        }


        private void BtnAdd_Click(object sender, EventArgs e) 
        {
            var editWindow = new InventoryEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync(); 
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (InventoryGrid.SelectedItem is not Inventory selected) return;

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить инвентарь «{selected.name}»?",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.inventory_id);

                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Инвентарь успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23503")
            {
                MessageBox.Show(
                    "Нельзя удалить инвентарь, так как на него ссылаются другие записи (например, тренировки).",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }
    }
}