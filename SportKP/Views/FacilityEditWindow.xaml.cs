using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;
using System.Windows.Controls;

namespace SportKP.Views
{
    public partial class FacilityEditWindow : Window
    {
        private readonly FacilityRepository _repo = new();
        private readonly Facility? _facility;
        public bool IsSaved { get; private set; } = false;

        public FacilityEditWindow(Facility? facility)
        {
            InitializeComponent();
            _facility = facility;

            if(_facility != null)
            {
                Title = "Редактирование сооружения";
                TypeSelectorPanel.Visibility = Visibility.Collapsed;
                LoadData();
            }
            else
            {
                Title = "Добавление сооружения";
                TypeSelector.SelectedItem = 0;
            }
        }

        private void LoadData()
        {
            NameBox.Text = _facility.name;
            CityBox.Text = _facility.city;
            StreetBox.Text = _facility.street;
            BuildingBox.Text = _facility.building;
            YearBox.Text = _facility.construction_year.ToString();

            if (_facility.TypeDisplay == "Спортзал")
            {
                HallFields.Visibility = Visibility.Visible;
                AreaBox.Text = _facility.area?.ToString();
                HeightBox.Text = _facility.ceiling_height?.ToString();
            }
            else if (_facility.TypeDisplay == "Корт")
            {
                CourtFields.Visibility = Visibility.Visible;
                SurfaceBox.Text = _facility.surface_type;
                HasRoofCheck.IsChecked = _facility.has_roof;
            }
            else if (_facility.TypeDisplay == "Стадион")
            {
                StadiumFields.Visibility = Visibility.Visible;
                CapacityBox.Text = _facility.stands_capacity?.ToString();
                GrassBox.Text = _facility.grass_type;
                HasTracksCheck.IsChecked = _facility.has_running_tracks;
            }
        }
        private void TypeSelector_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (TypeSelector.SelectedItem is not ComboBoxItem item) return;
            string type = item.Tag as string;
            HallFields.Visibility = type == "Спортзал" ? Visibility.Visible : Visibility.Collapsed;
            CourtFields.Visibility = type == "Корт" ? Visibility.Visible : Visibility.Collapsed;
            StadiumFields.Visibility = type == "Стадион" ? Visibility.Visible : Visibility.Collapsed;
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(CityBox.Text) ||
                string.IsNullOrWhiteSpace(StreetBox.Text) || string.IsNullOrWhiteSpace(BuildingBox.Text) ||
                !int.TryParse(YearBox.Text, out int year))
            {
                MessageBox.Show("Заполните все общие поля корректно.");
                return;
            }

            try
            {
                var facility = _facility ?? new Facility();

                facility.name = NameBox.Text.Trim();
                facility.city = CityBox.Text.Trim();
                facility.street = StreetBox.Text.Trim();
                facility.building = BuildingBox.Text.Trim();
                facility.construction_year = year;

                string type = "";
                if (_facility == null)
                    type = (TypeSelector.SelectedItem as ComboBoxItem)?.Tag as string;
                else
                    type = _facility.TypeDisplay;

                if (type == "Спортзал")
                {
                    facility.area = decimal.TryParse(AreaBox.Text, out decimal area) ? area : null;
                    facility.ceiling_height = decimal.TryParse(HeightBox.Text, out decimal height) ? height : null;
                }
                else if (type == "Корт")
                {
                    facility.surface_type = string.IsNullOrWhiteSpace(SurfaceBox.Text) ? null : SurfaceBox.Text.Trim();
                    facility.has_roof = HasRoofCheck.IsChecked;
                }
                else if (type == "Стадион")
                {
                    facility.stands_capacity = int.TryParse(CapacityBox.Text, out int cap) ? cap : null;
                    facility.grass_type = string.IsNullOrWhiteSpace(GrassBox.Text) ? null : GrassBox.Text.Trim();
                    facility.has_running_tracks = HasTracksCheck.IsChecked;
                }

                if (_facility == null)
                {
                    await _repo.CreateAsync(facility, type);
                }
                else
                {
                    await _repo.UpdateAsync(facility);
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