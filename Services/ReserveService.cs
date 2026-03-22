using pruebatecnica.Models;
using pruebatecnica.Models.DTO;
using pruebatecnica.Repositories.Interface;
using pruebatecnica.Services.Interface;

namespace pruebatecnica.Services
{
    public class ReserveService : IReserveService
    {
        private readonly IReserveRepository _context;

        public ReserveService(IReserveRepository context)
        {
            _context = context;
        }

        public async Task<object> GetRoomAvailability(int roomId, DateTime date)
        {
            var reserves = await _context.GetReserveFromRoom(roomId, date);

            var franjasReservadas = reserves.Select(r => new
            {
                HoraInicio = r.HoraInicio,
                HoraFin = r.HoraFin,
                Estado = r.IdEstadoNavigation?.Nombre
            }).OrderBy(f => f.HoraInicio).ToList();

            var availability = new
            {
                RoomId = roomId,
                Fecha = DateOnly.FromDateTime(date),
                FranjasReservadas = franjasReservadas,
                TotalReservas = reserves.Count
            };

            return await Task.FromResult(availability);
        }

        public async Task<Reserva> CreateReserve(ReserveDto reserve)
        {
            var newReserve = new Reserva
            {
                IdEspacio = reserve.IdRoom,
                HoraInicio = reserve.HoraInicio.ToTimeSpan(),
                HoraFin = reserve.HoraFin.ToTimeSpan(),
                Fecha = reserve.Fecha,
                IdUsuario = reserve.IdUsuario
            };
            var createdReserve = await _context.CreateReserve(newReserve);
            return createdReserve;
        }

        public async Task<List<Reserva>> MyReserves(int UserId)
        {
            var reserves = await _context.MyReserves(UserId);
            return reserves;
        }

        public async Task<List<Reserva>> GetAll()
        {
            var reserves = await _context.GetAll();
            return reserves;
        }

        public async Task<Boolean> UpdateReserve(int reserveId, int idEstado)
        {
            return await _context.UpdateReserve(reserveId, idEstado);
        }
    }
}
