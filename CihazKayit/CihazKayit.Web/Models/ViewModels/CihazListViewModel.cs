using System;

namespace CihazKayit.Web.Models.ViewModels
{
    public class CihazListViewModel
    {
        public int Id { get; set; }
        public string CihazMarkaModel { get; set; }
        public int CihazAdetBilgisi { get; set; }
        public string CihazAdi { get; set; }
        public string Konum { get; set; }
        public string HastaneAdi { get; set; }

        public int Puan { get; set; }
        public int AyniLokasyonPuan { get; set; }
        public int AyniLokasyonFarklıZamanPuan { get; set; }
        public int AyniLokasyonFarklıZamanCihazAdedi { get; set; }


        public int AyniLokasyonCihazAdedi { get; set; }
        public int FarkliLokasyonPuan { get; set; }
        
        public int FarkliLokasyonCihazAdedi { get; set; }
    }
}