using asimnt.Application.DTOs;
using asimnt.Application.Services;
using asimnt.Domain.Entities;
using Microsoft.AspNetCore.Http.HttpResults;
namespace asimnt.Application.onverters
{
    internal static  class UserConverters
    {
        public static User ToUserEntity(this UpdateUserRequestDto requestDto)
        {
            return new User
            {
                Name = requestDto.Name,
                Email = requestDto.Email,
            };

        }

public static AddUserResponseDto ToAddUserResponse(this UpdateUserRequestDto requestDto, DateTime createdAt)
        {

            return new AddUserResponseDto
            {
                Name = requestDto.Name,
                Email = requestDto.Email,
                CreatedAt = createdAt,
            };
        }

        

        public static AddUserResponseDto ModelConvert(this User user)
        {
            return new AddUserResponseDto
            {
                Email = user.Email,
                Name = user.Name,

            };
        }
        public static User ToUserEntity(this UpdateUserRequestDto requestDto, DateTime createdAt)
        {
            return new User
            {
                Id = requestDto.Id,
                Name = requestDto.Name,
                Email = requestDto.Email,
            };
        }
        public static AddUserResponseDto ToResponseDto(this User userEntity)
        {
            return new AddUserResponseDto
            {
                Id = userEntity.Id,
                Name = userEntity.Name,
                Email = userEntity.Email
            };
        }


        //Add dependency injection
        public static IServiceCollection AddUserService(this IServiceCollection services)
        {
            services.AddScoped<IUserService, UserService>();

            return services;
        }

        public static User ToUserEntity(this AddUserRequestDto requestDto)
             {
           return new User
              {
                Name = requestDto.Name,
                Email = requestDto.Email,
        
                 };
                }

    }
}
