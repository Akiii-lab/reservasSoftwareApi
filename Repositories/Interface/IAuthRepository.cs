using pruebatecnica.Models;

namespace pruebatecnica.Repositories.Interface
{
    public interface IAuthRepository
    {
        public Task<Usuario?> getUser(string email, string password);
    }
}
