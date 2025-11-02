using asimnt.Application.DTOs;

using asimnt.Application.onverters;
using asimnt.Domain.Entities;
using asimnt.Domain.Repositories;
using asimnt.Infrastructure.Repositories;
using System.Linq;

namespace asimnt.Application.Services;

public interface IUserService
{
    Task<AddUserResponseDto> AddUser(AddUserRequestDto requestDto);
    Task<IEnumerable<AddUserResponseDto>> GetAll();
    Task UpdateUser(UpdateUserRequestDto requestDto);

    Task DeleteUser(int id);
    Task<AddUserResponseDto> GetUserById(int id);
}
internal sealed class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

    public async Task<AddUserResponseDto> AddUser(AddUserRequestDto requestDto)
    {
        try
        {
            if (!requestDto.IsValid())
            {
                return UserErrors.InvalidRequest();
            }

            var userEntity = requestDto.ToUserEntity();

            await _userRepository.CreateAsync(userEntity);

            var response = UserConverters.ModelConvert(userEntity);

            return response;
        }
        catch (Exception ex)
        {
            throw new ArgumentException("Unexpected Error!", ex);
        }
    }

    public async Task<IEnumerable<AddUserResponseDto>> GetAll()
        {
            var userlst = await _userRepository.GetAllUsersAsync();
            return userlst.Select(s => UserConverters.ModelConvert(s));
        }
        public async Task UpdateUser(UpdateUserRequestDto requestDto)
        {
            try
            {
                if (!requestDto.IsValid())
                {
                    throw new ArgumentException("Invalid update request data.");
                }
                var userEntity = requestDto.ToUserEntity();
                await _userRepository.UpdateUserAsync(userEntity);
            }
            catch (Exception ex)
            {
                throw new ArgumentException("Unexpected Error during user update!", ex);
            }
        }

        public async Task DeleteUser(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }
            await _userRepository.DeleteUserAsync(id);
        }
        public async Task<AddUserResponseDto> GetUserById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Invalid User ID.");
            }

            var userEntity = await _userRepository.GetByIdAaync(id);

            if (userEntity == null)
            {
                return null;
            }

            return userEntity.ToResponseDto();
        }


       
    }
    public static class UserErrors
    {
        public static AddUserResponseDto InvalidRequest()
        {
            return new AddUserResponseDto();
        }
    };

