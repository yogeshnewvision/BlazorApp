using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace BlazorApp.Data
{
    // Simple in-memory implementation for local development/demo.
    // Replace with an HttpClient-based implementation that calls your real API.
    public class InMemoryAuthService : IAuthService
    {
        // username -> (password, email)
        private readonly ConcurrentDictionary<string, (string Password, string Email)> _users = new();

        public Task<AuthResult> LoginAsync(LoginRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return Task.FromResult(new AuthResult { Success = false, Message = "Invalid credentials." });

            if (_users.TryGetValue(request.Username, out var info) && info.Password == request.Password)
            {
                // return a dummy token
                return Task.FromResult(new AuthResult { Success = true, Message = "Login successful.", Token = Guid.NewGuid().ToString() });
            }

            return Task.FromResult(new AuthResult { Success = false, Message = "Username or password is incorrect." });
        }

        public Task<AuthResult> RegisterAsync(RegisterRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrWhiteSpace(request.Password))
                return Task.FromResult(new AuthResult { Success = false, Message = "Invalid registration data." });

            if (_users.ContainsKey(request.Username))
                return Task.FromResult(new AuthResult { Success = false, Message = "Username already exists." });

            // simple uniqueness on email
            foreach (var kv in _users)
            {
                if (kv.Value.Email.Equals(request.Email, StringComparison.OrdinalIgnoreCase))
                    return Task.FromResult(new AuthResult { Success = false, Message = "Email already registered." });
            }

            _users[request.Username] = (request.Password, request.Email);
            return Task.FromResult(new AuthResult { Success = true, Message = "Registration successful." });
        }

        public Task<bool> ForgotPasswordAsync(string email)
        {
            // In a real implementation, you'd send an email. Here we simulate success if email exists.
            foreach (var kv in _users)
            {
                if (kv.Value.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                {
                    return Task.FromResult(true);
                }
            }

            // We return true anyway to avoid exposing whether an email exists (common practice)
            return Task.FromResult(true);
        }
    }
}