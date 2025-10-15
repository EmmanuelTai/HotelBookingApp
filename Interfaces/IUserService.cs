using HotelBookingApp.DTOs;

namespace HotelBookingApp.Interfaces
{
    public interface IUserService
    {
        //Create user, get user by id, get all user, delete user

        Task<GetUserDto> CreateUserAsync (CreateUserDto userDetails);
        Task<GetUserDto>  GetUserByIdAsync (Guid id);
        Task<GetUserDto> GetAllUsers();
        Task<GetUserDto> DeleteUser(Guid id);
    }
}
