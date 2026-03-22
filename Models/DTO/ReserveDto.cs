namespace pruebatecnica.Models.DTO
{
    public class ReserveDto
    {
        public int IdRoom { get; set; }
        public TimeOnly HoraInicio { get; set; }
        public TimeOnly HoraFin { get; set; }
        public DateOnly Fecha { get; set; }
        public int IdUsuario { get; set; }
    }
}
