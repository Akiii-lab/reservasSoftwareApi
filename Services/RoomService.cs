using pruebatecnica.Repositories.Interface;
using pruebatecnica.Services.Interface;
using pruebatecnica.Models;
using pruebatecnica.Models.DTO;

namespace pruebatecnica.Services
{
    public class RoomService : IRoomService
    {
        private readonly IRoomsRepository _roomRepository;

        public RoomService(IRoomsRepository roomRepository)
        {
            _roomRepository = roomRepository;
        }

        public async Task<List<Espacio>> GetAllRooms()
        {
            return await _roomRepository.GetAll();
        }

        public async Task<Espacio> CreateRoom(EspacioDto room)
        {
            
            if (!TimeSpan.TryParse(room.HoraInicial, out TimeSpan horaInicial))
            {
                throw new ArgumentException("Formato de hora inicial inválido. Use formato HH:mm (ej: 09:00)");
            }

            if (!TimeSpan.TryParse(room.HoraFinal, out TimeSpan horaFinal))
            {
                throw new ArgumentException("Formato de hora final inválido. Use formato HH:mm (ej: 18:00)");
            }

            
            if (horaFinal <= horaInicial)
            {
                throw new ArgumentException("La hora final debe ser mayor que la hora inicial");
            }

            Espacio newRoom = new()
            {
                Nombre = room.Nombre,
                Ubicacion = room.Ubicacion,
                HoraInicial = horaInicial,
                HoraFinal = horaFinal,
                IdTipo = room.IdTipo,
                Capacidad = room.Capacidad,
                UrlImagen = room.UrlImagen,
                Equipamento = room.Equipamento,
                EstadoEspacio = 1,
            };

            return await _roomRepository.CreateRoom(newRoom);
        }
    }
}
