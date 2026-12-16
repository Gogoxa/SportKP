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
    public partial class CompetitionsView : UserControl
    {
        private readonly CompetitionRepository _repo = new();
        private readonly AwardRepository _awardRepo = new();
        private readonly User _user;
        private List<Competition> _all = new();

        public CompetitionsView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _all = await _repo.GetAllAsync(_user.athlete_id);
                ApplyFilter();
                if (_user.role == "admin" || _user.role == "organizer")
                {
                    BtnEdit.Visibility = Visibility.Visible;
                    BtnAdd.Visibility = Visibility.Visible;
                    BtnDelete.Visibility = Visibility.Visible;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки соревнований: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(c => c.name.ToLower().Contains(q)
                               || c.sport_name.ToLower().Contains(q)
                               || c.facility_name.ToLower().Contains(q)).ToList();

            CompetitionsGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }

        private async void BtnApply_Click(object sender, RoutedEventArgs e)
        {
            if (_user.role != "athlete" || !_user.athlete_id.HasValue) return;
            if (CompetitionsGrid.SelectedItem is not Competition selected) return;

            try
            {
                if (selected.has_application)
                {
                    var result = MessageBox.Show("Вы уверены, что хотите отменить свою заявку на это соревнование?",
                        "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                    if (result != MessageBoxResult.Yes) return;

                    await _repo.RemoveApplicationAsync(selected.competition_id, _user.athlete_id.Value);
                    selected.has_application = false;

                    MessageBox.Show("Заявка отменена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    await _repo.ApplyAsync(selected.competition_id, _user.athlete_id.Value);
                    selected.has_application = true;

                    MessageBox.Show("Заявка успешно подана!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                CompetitionsGrid_SelectionChanged(null, null);
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "P0001")
            {
                MessageBox.Show(pgEx.MessageText, "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (CompetitionsGrid.SelectedItem is not Competition selected) return;

            if (!selected.CanEdit)
            {
                MessageBox.Show("Нельзя редактировать соревнование, которое уже началось/прошло.");
                return;
            }

            var editWindow = new CompetitionEditWindow(selected);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();
            }
        }


        private void BtnAdd_Click(object sender, RoutedEventArgs e) 
        {
            var editWindow = new CompetitionEditWindow(null);
            editWindow.Owner = Window.GetWindow(this);
            editWindow.ShowDialog();

            if (editWindow.IsSaved)
            {
                _ = LoadAsync();   
            }
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e) 
        {
            if (CompetitionsGrid.SelectedItem is not Competition selected) return;

            if (!selected.CanEdit) 
            {
                MessageBox.Show("Нельзя удалить соревнование, которое уже началось или прошло.",
                    "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы уверены, что хотите удалить соревнование «{selected.name}»?\n\n" +
                "ВНИМАНИЕ! Все поданные заявки и выданные награды будут также удалены.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                await _repo.DeleteAsync(selected.competition_id);

                _all.Remove(selected);
                await LoadAsync();
                MessageBox.Show("Соревнование успешно удалено.");
            }
            catch (Npgsql.PostgresException pgEx) when (pgEx.SqlState == "23503" || pgEx.SqlState == "23001")
            {
                MessageBox.Show(
                    "Нельзя удалить соревнование, так как на него ссылаются другие данные.",
                    "Ошибка удаления", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления: {ex.Message}");
            }
        }

        private void CompetitionsGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CompetitionsGrid.SelectedItem is not Competition selected)
            {
                ActionPanel.Visibility = Visibility.Collapsed;
                return;
            }

            ActionPanel.Visibility = Visibility.Visible;

            BtnApply.Visibility = Visibility.Collapsed;
            BtnSummarize.Visibility = Visibility.Collapsed;
            StatusText.Visibility = Visibility.Collapsed; 
            StatusText.Text = ""; 

            if (_user.role == "athlete")
            {
                BtnSummarize.Visibility = Visibility.Collapsed;

                if (selected.has_application)
                {
                    if (selected.application_status == "Одобрена" || selected.application_status == "Отклонена")
                    {
                        BtnApply.Visibility = Visibility.Collapsed;
                        BtnApply.Content = "Заявка обработана";
                    }
                    else
                    {
                        BtnApply.Visibility = Visibility.Visible;
                        BtnApply.Content = "Отменить заявку";
                        BtnApply.Background = System.Windows.Media.Brushes.IndianRed;
                    }
                }
                else
                {
                    if (selected.start_date > DateTime.Today)
                    {
                        BtnApply.Visibility = Visibility.Visible;
                        BtnApply.Content = "Подать заявку";
                        BtnApply.Background = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Color.FromRgb(0x5B, 0x6C, 0xFF));
                    }
                    else
                    {
                        StatusText.Text = "Прием заявок завершен";
                        StatusText.Visibility = Visibility.Visible;
                        BtnApply.Visibility = Visibility.Collapsed; 
                    }
                }
            }
            else
            {
                BtnApply.Visibility = Visibility.Collapsed;

                if ((_user.role == "admin" || _user.role == "organizer") && selected.end_date < DateTime.Today)
                {
                    BtnSummarize.Visibility = Visibility.Visible;
                }
                else
                {
                    BtnSummarize.Visibility = Visibility.Collapsed;
                }
            }
        }

        private void BtnSummarize_Click(object sender, RoutedEventArgs e)
        {
            if (CompetitionsGrid.SelectedItem is not Competition selected) return;

            var win = new CompetitionResultsWindow(selected.competition_id, selected.name);
            win.Owner = Window.GetWindow(this);
            win.ShowDialog();

            _ = LoadAsync(); 
        }
    }
}