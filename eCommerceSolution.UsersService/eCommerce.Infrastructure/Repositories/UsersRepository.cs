using Dapper;
using eCommerce.Core.DTOs;
using eCommerce.Core.Entities;
using eCommerce.Core.RepositoryContracts;
using eCommerce.Infrastructure.DbContext;

namespace eCommerce.Infrastructure.Repositories;

internal class UsersRepository(DapperDbContext dapperDbContext) : IUsersRepository
{
    private readonly DapperDbContext _dapperDbContext = dapperDbContext;

    public async Task<ApplicationUser?> AddUserAsync(ApplicationUser user)
    {
        user.UserID = Guid.NewGuid();

        var query  = "INSERT INTO public.\"Users\" (\"UserID\", \"Email\", \"PersonName\", \"Password\", \"Gender\") " +
            "VALUES (@UserID, @Email, @PersonName, @Password, @Gender)";

        var affectedRows = await _dapperDbContext.DbConnection.ExecuteAsync(query, user);

        return affectedRows > 0 ? user : null;
    }

    public async Task<ApplicationUser?> GetUserByEmailAsync(string email, string password)
    {
        var user = await _dapperDbContext.DbConnection.QueryFirstOrDefaultAsync<ApplicationUser>(
            "SELECT * FROM public.\"Users\" WHERE \"Email\" = @Email AND \"Password\" = @Password", new { Email = email, Password = password });

        return user;
    }
    public async Task<ApplicationUser?> GetUserByUserID(Guid? userID)
    {
        var query = "SELECT * FROM public.\"Users\" WHERE \"UserID\" = @UserID";
        var parameters = new { UserID = userID };

        using var connection = _dapperDbContext.DbConnection;
        return await connection.QueryFirstOrDefaultAsync<ApplicationUser>(query, parameters);
    }
}
