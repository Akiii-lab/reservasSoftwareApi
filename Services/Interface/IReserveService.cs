using pruebatecnica.Models;
using pruebatecnica.Models.DTO;

namespace pruebatecnica.Services.Interface
{
    public interface IReserveService
    {
        public Task<object> GetRoomAvailability(int roomId, DateTime date);

        public Task<Reserva> CreateReserve (ReserveDto reserve);

        public Task<List<Reserva>> MyReserves (int UserId);

        public Task<List<Reserva>> GetAll();

        public Task<Boolean> UpdateReserve(int reserveId, int idEstado);
    }
}
