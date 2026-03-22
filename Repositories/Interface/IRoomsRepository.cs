using pruebatecnica.Models;

namespace pruebatecnica.Repositories.Interface
{
    public interface IRoomsRepository
    {
        public Task<List<Espacio>> GetAll();
        public Task<Espacio> CreateRoom(Espacio room);
    }
}
