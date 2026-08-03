using product0419.Domain.Entities;

namespace product0419.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);

        Task<User?> GetByUsernameAsync(string username);

        Task AddAsync(User user);
    }
}
