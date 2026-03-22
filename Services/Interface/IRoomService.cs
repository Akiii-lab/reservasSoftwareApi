using pruebatecnica.Models;
using pruebatecnica.Models.DTO;

namespace pruebatecnica.Services.Interface
{
    public interface IRoomService
    {
        public Task<List<Espacio>> GetAllRooms();
        public Task<Espacio> CreateRoom(EspacioDto room);
    }
}
