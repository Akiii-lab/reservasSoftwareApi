using pruebatecnica.Repositories.Interface;
using pruebatecnica.Data;
using pruebatecnica.Models;
using Microsoft.EntityFrameworkCore;

namespace pruebatecnica.Repositories
{
    public class ReserveRepository : IReserveRepository
    {
        private readonly AppDbContext _context;
        public ReserveRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Reserva>> GetAll()
        {
            var res = await _context.Reservas
                .Include(e => e.IdEspacioNavigation)
                .Include(e => e.IdEstadoNavigation)
                .ToListAsync();
            return res;
        }

        public async Task<List<Reserva>> GetReserveFromRoom(int roomId, DateTime date)
        {
            var dateOnly = DateOnly.FromDateTime(date);
            var reserves = await _context.Reservas
                .Where(r => r.IdEspacio == roomId && r.Fecha.HasValue && r.Fecha.Value == dateOnly)
                .Include(e => e.IdEspacioNavigation)
                .Include(e => e.IdEstadoNavigation)
                .ToListAsync();
            return reserves;
        }

        public async Task<Reserva> CreateReserve(Reserva reserve)
        {
           var reserveEntity = await _context.Reservas.AddAsync(reserve);
            await _context.SaveChangesAsync();
            return reserveEntity.Entity;
        }

        public async Task<List<Reserva>> MyReserves (int userId)
        {
            var reserves = await _context.Reservas
                .Where(r => r.IdUsuario == userId)
                .Include(e => e.IdEspacioNavigation)
                .Include(e => e.IdEstadoNavigation)
                .ToListAsync ();
            return reserves;
        }

        public async Task<Boolean> UpdateReserve (int reserveId, int IdEstado)
        {
            var reserve = await _context.Reservas.FirstOrDefaultAsync(e => e.Id == reserveId);

            if (reserve == null)
            {
                return false;
            }

            reserve.IdEstado = IdEstado;

            await _context.SaveChangesAsync();

            return true;
        }
    }
}
