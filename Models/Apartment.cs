using System.Collections.Generic;
using System.Drawing;

namespace emlakci.Models
{
    public class Apartment
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int DistrictId { get; set; }
        public int NeighborhoodId { get; set; }
        public int NetM2 { get; set; }
        public int GrossM2 { get; set; }
        public string RoomCount { get; set; }
        public int Floor { get; set; }
        public string Description { get; set; }

        public string AramaTipi { get; set; }

        // Ek Özellikler
        public bool EsyaliMi { get; set; }
        public bool TaksitliMi { get; set; }
        public bool Asansorlu { get; set; }
        public bool Otoparkli { get; set; }
        public bool Balkonlu { get; set; }
        public bool Depolu { get; set; }
        public bool Bahceli { get; set; }
        public bool KrediyeUygun { get; set; }

        public string DistrictName { get; set; }
        public string NeighborhoodName { get; set; }

        public List<Image> Images { get; set; } = new List<Image>();
        public List<int> ImageIds { get; set; } = new List<int>();

        public string FiyatGosterim => Price.ToString("N0");
        public string EsyaDurumu => EsyaliMi ? "Eşyalı" : "Eşyasız";
        public string TaksitDurumu => TaksitliMi ? "Taksitli" : "Taksitsiz";
    }
}