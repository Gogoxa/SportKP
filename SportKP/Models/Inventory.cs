using System;

namespace SportKP.Models
{
    public class Inventory : ObservableObject
    {
        private int _inventoryId;
        private int _sportId;
        private string _name = "";
        private string _material = "";
        private string _sportName = "";

        public int inventory_id { get => _inventoryId; set => SetProperty(ref _inventoryId, value); }
        public int sport_id { get => _sportId; set => SetProperty(ref _sportId, value); }
        public string name { get => _name; set => SetProperty(ref _name, value); }
        public string material { get => _material; set => SetProperty(ref _material, value); }
        public string sport_name { get => _sportName; set => SetProperty(ref _sportName, value); }
    }
}