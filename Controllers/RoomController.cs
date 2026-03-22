using Microsoft.AspNetCore.Mvc;
using pruebatecnica.Models.DTO;
using pruebatecnica.Services.Interface;

namespace pruebatecnica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoomController : ControllerBase
    {
        private readonly IRoomService _RoomService;

        public RoomController(IRoomService RoomService)
        {
            _RoomService = RoomService;
        }

        [HttpPost("create")]
        public async Task<IActionResult> Create([FromBody] EspacioDto espacio)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                var room = await _RoomService.CreateRoom(espacio);
                return Ok(room);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Error interno del servidor", details = ex.Message });
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var rooms = await _RoomService.GetAllRooms();

            return Ok(rooms);
        }
    }
}
