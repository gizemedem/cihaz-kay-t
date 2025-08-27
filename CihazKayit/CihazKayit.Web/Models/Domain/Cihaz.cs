namespace CihazKayit.Web.Models.Domain
{
    public class Cihaz
    {
        public int Id { get; set; }
        public int CihazAdetBilgisi { get; set; }
        public string CihazMarkaModel { get; set; }
        public string CihazAdi { get; set; }

        public string Konum { get; set; }
        public int HastaneId { get; set; }
        public int CihazId { get; set; }

        public int Puan { get; set; }
        public int AyniLokasyonPuan { get; set; }
        public int FarkliLokasyonPuan { get; set; }
        public int AyniLokasyonCihazAdedi { get; set; }
        public int FarkliLokasyonCihazAdedi { get; set; }
        public int AyniLokasyonFarklıZamanCihazAdedi { get; set; }


    }
}
