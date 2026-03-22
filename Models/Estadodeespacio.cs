using System.Text.Json.Serialization;

namespace pruebatecnica.Models
{
    public class Estadodeespacio
    {
        public int Id { get; set; }
        public string? nombre { get; set; }

        [JsonIgnore]
        public virtual ICollection<Espacio> Espacios { get; set; } = new List<Espacio>();
    }
}
