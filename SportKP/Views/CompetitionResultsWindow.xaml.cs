using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SportKP.Views
{
    /// <summary>
    /// Логика взаимодействия для CompetitionResultsWindow.xaml
    /// </summary>
    public partial class CompetitionResultsWindow : Window
    {
        private readonly ApplicationRepository _appRepo = new();
        private readonly AwardRepository _awardRepo = new();
        private readonly int _competitionId;

        public CompetitionResultsWindow(int competitionId, string competitionName)
        {
            InitializeComponent();
            _competitionId = competitionId;
            TitleText.Text = $"Итоги соревнования: {competitionName}";
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async System.Threading.Tasks.Task LoadDataAsync()
        {
            try
            {
                var apps = await _appRepo.GetApplicationsForCompetitionAsync(_competitionId);

                var rows = apps.Select(a => new ResultRow
                {
                    application_id = a.application_id,
                    athlete_name = a.athlete_name,
                    status = a.status
                }).ToList();

                ResultsGrid.ItemsSource = rows;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки заявок: {ex.Message}");
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            var rows = ResultsGrid.ItemsSource as List<ResultRow>;
            if (rows == null) return;

            bool hasAwards = await _awardRepo.HasAwardsForCompetitionAsync(_competitionId);
            if (hasAwards)
            {
                MessageBox.Show("Итоги этого соревнования уже были подведены ранее. Изменения запрещены.",
                    "Действие запрещено", MessageBoxButton.OK, MessageBoxImage.Warning);
                Close();
                return;
            }
            try
            {
                foreach (var row in rows)
                {
                    await _appRepo.UpdateStatusAsync(row.application_id, row.status);

                    if (!string.IsNullOrEmpty(row.place) && !string.IsNullOrEmpty(row.award_type))
                    {
                        await _awardRepo.CreateAwardAsync(row.application_id, row.award_type, row.place, DateTime.Today);
                    }
                }

                MessageBox.Show("Итоги соревнования успешно сохранены!");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения итогов: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }

    public class ResultRow : ObservableObject
    {
        public int application_id { get; set; }
        public string athlete_name { get; set; }

        private string _status = "На рассмотрении";
        public string status { get => _status; set => SetProperty(ref _status, value); }

        private string? _place;
        public string? place { get => _place; set => SetProperty(ref _place, value); }

        private string? _award_type;
        public string? award_type { get => _award_type; set => SetProperty(ref _award_type, value); }
    }
}
