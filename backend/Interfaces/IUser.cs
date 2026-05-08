using System.Collections.Generic;
using System.Threading.Tasks;
using CrudApp.DTOs;

namespace CrudApp.Interfaces
{
    public interface IUser
    {
        Task<UserDto> RegisterAsync(RegisterDto dto);
        Task<LoginResponseDto> LoginAsync(LoginDto dto);
        Task<UserDto> GetUserByIdAsync(int id);
        Task<List<UserDto>> GetAllUsersAsync();
    }
}