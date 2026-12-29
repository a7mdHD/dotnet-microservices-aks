using eCommerce.Core.Entities;

namespace eCommerce.Core.RepositoryContracts;

public interface IUsersRepository
{
    Task<ApplicationUser?> AddUserAsync(ApplicationUser user);
    Task<ApplicationUser?> GetUserByEmailAsync(string email, string password);
    Task<ApplicationUser?> GetUserByUserID(Guid? userID);
}
