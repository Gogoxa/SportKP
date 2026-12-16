using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class LogView : UserControl
    {
        private readonly AuditLogRepository _repo = new();

        public LogView()
        {
            InitializeComponent();
            Loaded += async (_, _) => await LoadLogsAsync();
        }

        private async System.Threading.Tasks.Task LoadLogsAsync()
        {
            try
            {
                ApplicationsGrid.ItemsSource = await _repo.GetApplicationsLogAsync();
                TrainingsGrid.ItemsSource = await _repo.GetTrainingsLogAsync();
                CompetitionsGrid.ItemsSource = await _repo.GetCompetitionsLogAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки логов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private async void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            await LoadLogsAsync();
            MessageBox.Show("Журнал обновлен.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}