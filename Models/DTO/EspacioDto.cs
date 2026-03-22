using System.ComponentModel.DataAnnotations;

namespace pruebatecnica.Models.DTO
{
    public class EspacioDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es requerido")]
        [StringLength(50, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 50 caracteres")]
        public string? Nombre { get; set; }

        [Required(ErrorMessage = "La ubicación es requerida")]
        [StringLength(50, ErrorMessage = "La ubicación no puede exceder 50 caracteres")]
        public string? Ubicacion { get; set; }

        [Required(ErrorMessage = "La hora inicial es requerida")]
        public string? HoraInicial { get; set; }

        [Required(ErrorMessage = "La hora final es requerida")]
        public string? HoraFinal { get; set; }

        [Required(ErrorMessage = "El tipo de espacio es requerido")]
        [Range(1, int.MaxValue, ErrorMessage = "El tipo de espacio debe ser válido")]
        public int? IdTipo { get; set; }

        [StringLength(255, ErrorMessage = "La URL de la imagen no puede exceder 255 caracteres")]
        public string? UrlImagen { get; set; }

        [Required(ErrorMessage = "La capacidad es requerida")]
        [Range(1, 1000, ErrorMessage = "La capacidad debe estar entre 1 y 1000")]
        public int Capacidad { get; set; }

        [StringLength(255, ErrorMessage = "El equipamento no puede exceder 255 caracteres")]
        public string? Equipamento { get; set; }

        public int? EstadoEspacio { get; set; }
    }
}
