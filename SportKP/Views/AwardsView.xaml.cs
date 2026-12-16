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
    public partial class AwardsView : UserControl
    {
        private readonly AwardRepository _repo = new();
        private readonly User _user;
        private List<Award> _all = new();

        public AwardsView(User user)
        {
            InitializeComponent();
            _user = user;
            Loaded += async (_, _) => await LoadAsync();
        }

        private async Task LoadAsync()
        {
            try
            {
                _all = await _repo.GetAwardsAsync(_user);
                ApplyFilter();

                if (_user.role == "athlete")
                {
                    AthleteInfoPanel.Visibility = Visibility.Collapsed;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки наград: {ex.Message}");
            }
        }

        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilter();

        private void ApplyFilter()
        {
            var q = SearchBox.Text.Trim().ToLower();
            var filtered = string.IsNullOrEmpty(q)
                ? _all
                : _all.Where(a => a.competition_name.ToLower().Contains(q)
                               || a.award_type.ToLower().Contains(q)
                               || a.place.ToLower().Contains(q)).ToList();

            AwardsGrid.ItemsSource = filtered;
            CountText.Text = $"Всего: {filtered.Count}";
        }
    }
}