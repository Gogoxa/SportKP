using SportKP.Models;
using SportKP.Repositories;
using System;
using System.Windows;

namespace SportKP.Views
{
    public partial class InventoryEditWindow : Window
    {
        private readonly InventoryRepository _repo = new();
        private readonly SportRepository _sportRepo = new();
        private readonly Inventory? _inventory;

        public bool IsSaved { get; private set; } = false;

        public InventoryEditWindow(Inventory inventory)
        {
            InitializeComponent();
            _inventory = inventory;
            Loaded += async (_, _) => await LoadDataAsync();
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var sports = await _sportRepo.GetAllAsync();
                SportBox.ItemsSource = sports;

                if (_inventory != null)
                {
                    Title = "Редактирование инвентаря";
                    NameBox.Text = _inventory.name;
                    MaterialBox.Text = _inventory.material;
                    SportBox.SelectedValue = _inventory.sport_id;
                }
                else
                {
                    Title = "Добавление инвентаря";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}");
            }
        }

        private async void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameBox.Text) || string.IsNullOrWhiteSpace(MaterialBox.Text))
            {
                MessageBox.Show("Заполните название и материал.");
                return;
            }
            if (SportBox.SelectedValue == null)
            {
                MessageBox.Show("Выберите вид спорта (связь с другой таблицей).");
                return;
            }

            try
            {
                var name = NameBox.Text.Trim();
                var material = MaterialBox.Text.Trim();
                var sportId = (int)SportBox.SelectedValue;
                var selectedSport = SportBox.SelectedItem as Sport;

                if (_inventory == null)
                {
                    await _repo.CreateAsync(sportId, name, material);
                }
                else
                {
                    await _repo.UpdateAsync(_inventory.inventory_id, sportId, name, material);

                    _inventory.name = name;
                    _inventory.material = material;
                    _inventory.sport_id = sportId;
                    if (selectedSport != null) _inventory.sport_name = selectedSport.name;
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