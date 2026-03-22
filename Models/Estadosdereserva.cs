using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace pruebatecnica.Models;

public partial class Estadosdereserva
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    [JsonIgnore]
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
