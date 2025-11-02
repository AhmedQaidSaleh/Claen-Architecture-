using asimnt.Domain.Entities;
namespace asimnt.Domain.Repositories
{
    public interface IUserRepository
    {
        Task UpdateUserAsync(User user);
        Task CreateAsync(User user);

        Task<IEnumerable<User>> GetAllUsersAsync();
        Task<User> GetByIdAaync(int id);
        Task DeleteUserAsync(int id);
        
    }
}
