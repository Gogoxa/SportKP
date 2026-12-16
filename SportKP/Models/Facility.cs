using System;

namespace SportKP.Models
{
    public class Facility : ObservableObject
    {
        private int _facilityId;
        private string _name = "";
        private string _city = "";
        private string _street = "";
        private string _building = "";
        private int _constructionYear;

        private decimal? _area;
        private decimal? _ceilingHeight;
        private string? _surfaceType;
        private bool? _hasRoof;
        private int? _standsCapacity;
        private string? _grassType;
        private bool? _hasRunningTracks;

        public int facility_id { get => _facilityId; set => SetProperty(ref _facilityId, value); }
        public string name { get => _name; set => SetProperty(ref _name, value); }
        public string city { get => _city; set => SetProperty(ref _city, value); }
        public string street { get => _street; set => SetProperty(ref _street, value); }
        public string building { get => _building; set => SetProperty(ref _building, value); }
        public int construction_year { get => _constructionYear; set => SetProperty(ref _constructionYear, value); }

        public decimal? area { get => _area; set => SetProperty(ref _area, value); }
        public decimal? ceiling_height { get => _ceilingHeight; set => SetProperty(ref _ceilingHeight, value); }
        public string? surface_type { get => _surfaceType; set => SetProperty(ref _surfaceType, value); }
        public bool? has_roof { get => _hasRoof; set => SetProperty(ref _hasRoof, value); }
        public int? stands_capacity { get => _standsCapacity; set => SetProperty(ref _standsCapacity, value); }
        public string? grass_type { get => _grassType; set => SetProperty(ref _grassType, value); }
        public bool? has_running_tracks { get => _hasRunningTracks; set => SetProperty(ref _hasRunningTracks, value); }

        public string TypeDisplay
        {
            get
            {
                if (area.HasValue || ceiling_height.HasValue) return "Спортзал";
                if (surface_type != null || has_roof.HasValue) return "Корт";
                if (stands_capacity.HasValue || grass_type != null || has_running_tracks.HasValue) return "Стадион";
                return "Сооружение";
            }
        }

        public string AddressDisplay => $"{city}, ул. {street}, д. {building}";
        public string RoofDisplay => has_roof == true ? "Есть" : has_roof == false ? "Нет" : "—";
        public string TracksDisplay => has_running_tracks == true ? "Есть" : has_running_tracks == false ? "Нет" : "—";
    }
}