using HotelBookingApp.Context;
using HotelBookingApp.DTOs;
using HotelBookingApp.Interfaces;
using HotelBookingApp.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace HotelBookingApp.Repository
{
    public class UserRepository : IUserService
    {
        private readonly BookingContext _bookingContext;
        public UserRepository(BookingContext bookingContext)
        {
            _bookingContext = bookingContext;
        }
        public async Task<GetUserDto> CreateUserAsync(CreateUserDto userDetails)
        {
            try
            {
                var userExists = await _bookingContext.Users.AnyAsync(u => u.Email == userDetails.Email);
                if (userExists)
                {
                    return null;
                }

                var userr = new User
                {
                    Name = userDetails.Name,
                    Email = userDetails.Email,
                    PhoneNo = userDetails.PhoneNo,
                };
                await _bookingContext.Users.AddAsync(userr);
                await _bookingContext.SaveChangesAsync();

                var userDto = new GetUserDto
                {
                    Name = userr.Name,
                    Email = userr.Email,
                    PhoneNo = userr.PhoneNo,
                };

                return userDto;
            }
            
            catch (Exception ex) { return null; }    
        }

        public Task<GetUserDto> DeleteUser(Guid id)
        {
            throw new NotImplementedException();
        }

        public Task<GetUserDto> GetAllUsers()
        {
            throw new NotImplementedException();
        }

        public Task<GetUserDto> GetUserByIdAsync(Guid id)
        {
            throw new NotImplementedException();
        }
    }
}
