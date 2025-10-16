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

        public async Task<bool> DeleteUser(Guid id)
        {
            try
            {
                var user= await _bookingContext.Users.FindAsync(id);
                if(user is null)
                {
                    return false;
                }
                _bookingContext.Users.Remove(user);
                await _bookingContext.SaveChangesAsync();
                return true;
            }
            catch (Exception ex) 
            {
                return false;
            }
        }

        public async Task<List<GetUserDto>> GetAllUsers()
        {
            try
            {
                var users = await _bookingContext.Users.Select(u => new GetUserDto
                {
                    Name = u.Name,
                    Email = u.Email,
                    PhoneNo = u.PhoneNo
                }).ToListAsync();
                if (users.Count == 0) 
                {
                    return null;
                }
                return users; 
            }
            catch (Exception ex) 
            {
                return null;
            }
        }

        public async Task<GetUserDto> GetUserByIdAsync(Guid id)
        {
            try
            {
                var user = await _bookingContext.Users.FindAsync(id);
                if(user is null)
                {
                    return null;
                }
                var response = new GetUserDto
                {
                    Name= user.Name,
                    Email= user.Email,
                    PhoneNo= user.PhoneNo
                };
                return response;
            }
            catch (Exception ex) 
            {
                return null;    
            }
        }

        public async Task<GetUserDto> UpdateUserAsync(CreateUserDto userDetails, Guid id)
        {
            try
            {
                var user = await _bookingContext.Users.FindAsync(id);
                if (user is null) 
                {
                    return null;
                }
                
                var user = new User
                {
                    Name = userDetails.Name,
                    Email = userDetails.Email,
                    PhoneNo = userDetails.PhoneNo,
                };
                user.Name ?? userDetails.Name = user.Name;
            }
            catch (Exception ex) 
            {
            
            }
        }
    }
}
