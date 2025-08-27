using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace CihazKayit.Web.Models.ViewModels
{
    public class CihazKayitViewModel
    {
        public int Id { get; set; }
        public CihazKayitFormModel FormModel { get; set; } = new CihazKayitFormModel();

        [Required]
        public List<SelectListItem> Hastaneler { get; set; } = new List<SelectListItem>(); 

        [Required]
        public List<SelectListItem> CihazAdlari { get; set; } = new List<SelectListItem>(); 
    }
}