using System.Threading.Tasks;

namespace BlazorApp.Data
{
    public interface IAuthService
    {
        Task<AuthResult> LoginAsync(LoginRequest request);
        Task<AuthResult> RegisterAsync(RegisterRequest request);
        Task<bool> ForgotPasswordAsync(string email);
    }
}