using EMployemanage.DTOs;

namespace EMployemanage.Interface
{
    public interface IAuthService
    {
        Task<bool> RegisterAsync(UserRegisterDto dto);

        Task<string?> LoginAsync(UserLoginDto dto);
    }
}
