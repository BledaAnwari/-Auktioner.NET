using System.ComponentModel.DataAnnotations;

namespace GammaltGlimmer.Models
{
    public class Forsaljningsobjekt
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Du måste ange ett ID")]
        [RegularExpression(@"^[A-Z]{3}[0-9]{6}$", ErrorMessage = "ID måste vara 3 bokstäver och 6 siffror (t.ex. ABC123456)")]
        [Display(Name = "Objekt-ID")]
        public string ObjektId { get; set; } = string.Empty;

        [Required(ErrorMessage = "Namn krävs")]
        [Display(Name = "Objekt")]
        public string Namn { get; set; } = string.Empty;

        [Required(ErrorMessage = "Beskrivning saknas")]
        [Display(Name = "Beskrivning")]
        public string Beskrivning { get; set; } = string.Empty;

        [Range(1000, 2100, ErrorMessage = "Ange ett giltigt årtal")]
        [Display(Name = "Årtionde (År)")]
        public int Artionde { get; set; }

        [Required(ErrorMessage = "Kategori krävs")]
        public string Kategori { get; set; } = string.Empty;

        [Range(0, double.MaxValue, ErrorMessage = "Pris kan inte vara negativt")]
        [Display(Name = "Inköpspris")]
        public decimal Inkopspris { get; set; }

        [Range(0, double.MaxValue)]
        [Display(Name = "Utgångspris")]
        public decimal Utgangspris { get; set; }

        [Display(Name = "Slutpris")]
        public decimal? Slutpris { get; set; }

        [Display(Name = "Såld")]
        public bool ArSald { get; set; }

        public string? SaljarId { get; set; }
    }
}