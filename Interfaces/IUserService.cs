using HotelBookingApp.DTOs;
using HotelBookingApp.Models;
using Microsoft.Extensions.Configuration.UserSecrets;

namespace HotelBookingApp.Interfaces
{
    public interface IUserService
    {
        //Create user, get user by id, get all user, delete user

        Task<GetUserDto> CreateUserAsync (CreateUserDto userDetails);
        Task<GetUserDto>  GetUserByIdAsync (Guid id);
        Task<List<GetUserDto>> GetAllUsers();
        Task<GetUserDto> UpdateUserAsync(CreateUserDto userDetails, Guid id);
        Task<bool> DeleteUser(Guid id);
    }
}
