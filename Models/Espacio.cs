using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace pruebatecnica.Models;

public partial class Espacio
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public string? Ubicacion { get; set; }

    public TimeSpan? HoraInicial { get; set; }

    public TimeSpan? HoraFinal { get; set; }

    public int? IdTipo { get; set; }

    public string? UrlImagen { get; set; }

    public int? Capacidad { get; set; }

    public string? Equipamento { get; set; }

    public int? EstadoEspacio {  get; set; }

    public virtual Tiposdeespacio? IdTipoNavigation { get; set; }

    [JsonIgnore]
    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();

    public virtual Estadodeespacio? EstadoEspacioNavigation { get; set; }
}
