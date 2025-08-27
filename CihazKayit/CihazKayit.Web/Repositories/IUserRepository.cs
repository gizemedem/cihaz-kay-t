using CihazKayit.Web.Models.Domain;

namespace CihazKayit.Web.Repositories
{
    public interface IUserRepository
    {
        Task<User> GetUserByUsernameAsync(string username);
        Task<User> GetUserByIdAsync(int id);
        Task<bool> ValidateUserAsync(string username, string password);
        Task UpdateLastLoginAsync(int userId);
    }
}
