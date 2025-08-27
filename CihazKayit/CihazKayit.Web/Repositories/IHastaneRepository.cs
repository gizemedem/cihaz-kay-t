using CihazKayit.Web.Models.Domain;

namespace CihazKayit.Web.Repositories
{
    public interface IHastaneRepository
    {
        Task<List<Hastane>> GetAllAsync();
    }
}
