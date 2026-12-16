using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class SportEditWindow : Window
    {
        private readonly SportRepository _repo = new();
        private readonly Sport? _sport;

        public bool IsSaved { get; private set; } = false;

        public SportEditWindow(Sport sport)
        {
            InitializeComponent();
            _sport = sport;

            if (_sport != null) 
            {
                Title = "Редактирование вида спорта";
                LoadData();
            }
            else
            {
                Title = "Добавление вида спорта";
            }
        }

        private void LoadData()
        {
            NameBox.Text = _sport.name;

            foreach (ComboBoxItem item in TypeBox.Items)
                if ((string)item.Tag == _sport.sport_type) { TypeBox.SelectedItem = item; break; }

            foreach (ComboBoxItem item in SeasonBox.Items)
                if ((string)item.Tag == _sport.seasonality) { SeasonBox.SelectedItem = item; break; }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text))
            {
                MessageBox.Show("Введите название вида спорта.");
                return;
            }
            if (TypeBox.SelectedItem == null || SeasonBox.SelectedItem == null)
            {
                MessageBox.Show("Выберите тип и сезонность.");
                return;
            }

            try
            {
                var name = NameBox.Text.Trim();
                var type = (TypeBox.SelectedItem as ComboBoxItem)?.Tag as string;
                var season = (SeasonBox.SelectedItem as ComboBoxItem)?.Tag as string;

                if(_sport == null)
                {
                    await _repo.CreateAsync(name, type!, season!);
                }
                else
                {
                    await _repo.UpdateAsync(_sport.sport_id, name, type!, season!);

                    _sport.name = name;
                    _sport.sport_type = type!;
                    _sport.seasonality = season!;
                }

                IsSaved = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) => Close();
    }
}