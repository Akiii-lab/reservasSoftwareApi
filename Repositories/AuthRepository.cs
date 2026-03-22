using Microsoft.EntityFrameworkCore;
using pruebatecnica.Data;
using pruebatecnica.Models;
using pruebatecnica.Repositories.Interface;

namespace pruebatecnica.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly AppDbContext _context;

        public AuthRepository(AppDbContext context)
        {
            _context = context;
        }


        public async Task<Usuario?> getUser(string email, string password)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(e => e.Correo == email && e.Contraseña == password);
        }
    }
}
