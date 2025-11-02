
using asimnt.Domain.Entities;
using asimnt.Domain.Repositories;

namespace asimnt.Infrastructure.Repositories;

internal sealed class UserRepository : IUserRepository
{

    private readonly List<User> _userList = new List<User>
    {
        new User
        {
            Id = 1,
            Name = "Ahmad",
            Email = "ahmad@gmail.com"
        },
        new User
        {
            Id = 2,
            Name = "Qaid",
            Email = "qaid@gmail.com"
        },
        new User
        {
            Id = 3,
            Name = "Saleh",
            Email = "saleh@gmail.com"
        }
    };
    public async Task CreateAsync(User user)
    {
        //  var userList = new List<User>(); // temporary db table , we will configure database next day

        //   userList.Add(user);  // add new user to the table 
        _userList.Add(user);

        await Task.CompletedTask;
    }

    public Task DeleteUserAsync(int id)
    {
        _userList.RemoveAll(u => u.Id == id);

        return Task.CompletedTask;
    }

    public Task<IEnumerable<User>> GetAllUsersAsync()
    {
        return Task.FromResult<IEnumerable<User>>(_userList);
    }

    public Task<User> GetByIdAaync(int id)
    {
        User user = _userList.FirstOrDefault(u => u.Id == id);

        return Task.FromResult(user);
    }
    public  Task UpdateUserAsync(User user)
    {
        User existingUser = _userList.FirstOrDefault(u => u.Id == user.Id);

        if (existingUser != null)
        {
            existingUser.Name = user.Name;

        }

        return Task.CompletedTask;
    }
}
