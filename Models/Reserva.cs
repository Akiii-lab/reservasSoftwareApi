using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace pruebatecnica.Models;

public partial class Reserva
{
    public Reserva()
    {
        IdEstado = 3;
    }

    public int Id { get; set; }

    public int? IdUsuario { get; set; }

    public int? IdEspacio { get; set; }

    public TimeSpan? HoraInicio { get; set; }

    public TimeSpan? HoraFin { get; set; }

    public DateOnly? Fecha { get; set; }

    public int? IdEstado { get; set; }

    public virtual Espacio? IdEspacioNavigation { get; set; }

    public virtual Estadosdereserva? IdEstadoNavigation { get; set; }

    [JsonIgnore]
    public virtual Usuario? IdUsuarioNavigation { get; set; }

    public virtual ICollection<Notifiacione> Notifiaciones { get; set; } = new List<Notifiacione>();
}
