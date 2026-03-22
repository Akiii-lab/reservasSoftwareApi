using Microsoft.EntityFrameworkCore;
using pruebatecnica.Data;
using pruebatecnica.Models;
using pruebatecnica.Repositories.Interface;

namespace pruebatecnica.Repositories
{
    public class RoomRepository : IRoomsRepository
    {
        private readonly AppDbContext _context;

        public RoomRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Espacio>> GetAll()
        {
            return await _context.Espacios.ToListAsync();
        }

        public async Task<Espacio> CreateRoom(Espacio room)
        {
            var entityEntry = await _context.Espacios.AddAsync(room);
            await _context.SaveChangesAsync();
            return entityEntry.Entity;
        }
    }
}
