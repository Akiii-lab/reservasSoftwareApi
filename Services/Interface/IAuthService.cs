using pruebatecnica.Models;

namespace pruebatecnica.Services.Interface
{
    public interface IAuthService
    {
        public Task<LoginResponse?> Login(string email, string password);
    }
}
