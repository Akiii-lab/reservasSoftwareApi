using Microsoft.AspNetCore.Mvc;
using pruebatecnica.Models.DTO;
using pruebatecnica.Services.Interface;
using System.Text.Json;

namespace pruebatecnica.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReserveController : ControllerBase
    {
        private readonly IReserveService _ReserveService;

        public ReserveController(IReserveService ReserveService)
        {
            _ReserveService = ReserveService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reserves = await _ReserveService.GetAll();

            return Ok(reserves);
        }

        [HttpGet("room/{roomId}/availability")]
        public async Task<IActionResult> GetAvailability(int roomId, [FromQuery] DateTime date)
        {
            var availability = await _ReserveService.GetRoomAvailability(roomId, date);
            return Ok(availability);
        }

        [HttpPost("create")]
        public async Task<IActionResult> CreateReserve([FromBody] ReserveDto reserve)
        {
            var result = await _ReserveService.CreateReserve(reserve);
            if (result != null)
            {
                return Ok("Reserva creada exitosamente.");
            }
            else
            {
                return BadRequest("No se pudo crear la reserva. Verifique la disponibilidad.");
            }
        }

        [HttpGet("myreserves/{userId}")]
        public async Task<IActionResult> MyReserves(int userId)
        {
            var reserves = await _ReserveService.MyReserves(userId);
            return Ok(reserves);
        }

        [HttpPatch("{idReserve}")]
        public async Task<IActionResult> UpdateReserve(int idReserve, [FromBody] StateReserveDto StateReserv)
        {
            var res = await _ReserveService.UpdateReserve(idReserve, StateReserv.IdEstado);

            return Ok("Estado de reserva actualizada correctamente");
        }
    }
}
