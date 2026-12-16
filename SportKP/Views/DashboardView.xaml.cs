using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class DashboardView : UserControl
    {
        private readonly DashboardRepository _repo = new();

        public DashboardView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadStatsAsync();
        }

        private async System.Threading.Tasks.Task LoadStatsAsync()
        {
            try
            {
                var stats = await _repo.GetStatsAsync();

                TxtCoaches.Text = stats.CoachesCount.ToString();
                TxtAthletes.Text = stats.AthletesCount.ToString();
                TxtClubs.Text = stats.ClubsCount.ToString();
                TxtCompetitions.Text = stats.CompetitionsCount.ToString();
                TxtFacilities.Text = stats.FacilitiesCount.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статистики: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}