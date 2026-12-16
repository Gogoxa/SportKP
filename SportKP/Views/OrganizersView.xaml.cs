using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace SportKP.Views
{
    public partial class OrganizersView : UserControl
    {
        private readonly OrganizerRepository _repo = new();
        private readonly User _user;
        private List<Organizer> _all = new();

        public OrganizersView(User user)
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
                MessageBox.Show($"Ошибка загрузки организаторов: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(o => o.name.ToLower().Contains(q)
                               || o.email.ToLower().Contains(q)).ToList();

            OrganizersGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (OrganizersGrid.SelectedItem is not Organizer selected) return;

            var editWindow = new OrganizerEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                ApplyFilter(); 
            }
        }

        private void BtnCreateAccount_Click(object sender, RoutedEventArgs e)
        {
            if (OrganizersGrid.SelectedItem is not Organizer selected) return;

            var accWindow = new CreateAccountWindow(selected.organizer_id, "organizer", selected.name);

            accWindow.Owner = Window.GetWindow(this);
            accWindow.ShowDialog();

            if (accWindow.IsCreated)
            {
                _ = LoadAsync();
            }
        }

        private void OrganizersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (OrganizersGrid.SelectedItem is not Organizer selected) return;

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
            var editWindow = new OrganizerEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();
            }
        }

        private async void BtnDelete_Click(object sender, EventArgs e)
        {
            if (OrganizersGrid.SelectedItem is not Organizer selected) return;

            string warningMessage = $"Вы уверены, что хотите удалить организатора «{selected.name}»?";
            if (selected.has_account)
            {
                warningMessage += "\n\nВНИМАНИЕ! У этого организатора есть привязанный аккаунт. Он также будет удален.";
            }

            var result = MessageBox.Show(warningMessage, "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.organizer_id);
                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Организатор успешно удален.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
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