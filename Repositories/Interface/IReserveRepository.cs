using pruebatecnica.Models;

namespace pruebatecnica.Repositories.Interface
{
    public interface IReserveRepository
    {
        public Task<List<Reserva>> GetReserveFromRoom(int roomId, DateTime date);
        public Task<List<Reserva>> GetAll();
        public Task<Reserva> CreateReserve(Reserva reserve);
        public Task<List<Reserva>> MyReserves (int UserId);

        public Task<Boolean> UpdateReserve(int reserveId, int IdEstado);
    }
}
