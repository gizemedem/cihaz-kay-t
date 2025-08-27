using CihazKayit.Web.Models.Domain;
using CihazKayit.Web.Models.ViewModels;

namespace CihazKayit.Web.Repositories
{
    public interface ICihazRepository
    {
        Task<List<CihazListViewModel>> GetAllForGridAsync();
        Task<Cihaz> GetByIdAsync(int id);
        Task AddAsync(Cihaz cihaz);
        Task UpdateAsync(Cihaz cihaz); 
        Task<bool> DeleteAsync(int id);
        Task<List<Cihaz>> GetAllAsync();


    }
}
