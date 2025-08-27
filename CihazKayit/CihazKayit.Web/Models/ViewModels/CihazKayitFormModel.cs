using System.ComponentModel.DataAnnotations;
using System.Reflection.Metadata;

namespace CihazKayit.Web.Models.ViewModels
{
    public class CihazKayitFormModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Hastane seçimi zorunludur.")]
        public int HastaneId { get; set; }
        [Required(ErrorMessage = "Cihaz seçimi zorunludur.")]
        public int CihazId { get; set; }

        [Required(ErrorMessage = "Cihaz adedi boş bırakılamaz.")]
        [Range(1, int.MaxValue, ErrorMessage = "Cihaz adedi 1 veya daha fazla olmalıdır.")]
        public int CihazAdetBilgisi { get; set; }

        [Required(ErrorMessage = "Cihaz adı boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Cihaz adı en fazla 100 karakter olmalıdır.")]
        public string CihazMarkaModel { get; set; }

        [Required(ErrorMessage = "Konum boş bırakılamaz.")]
        [StringLength(100, ErrorMessage = "Konum en fazla 100 karakter olmalıdır.")]
        public string Konum { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Cihaz adedi 0 veya daha fazla olmalıdır.")]
        public int AyniLokasyonCihazAdedi { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Cihaz adedi 0 veya daha fazla olmalıdır.")]
        public int FarkliLokasyonCihazAdedi { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Cihaz adedi 0 veya daha fazla olmalıdır.")]

        public int AyniLokasyonFarklıZamanCihazAdedi { get; set; }

    }
}
