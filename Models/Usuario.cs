using System;
using System.Collections.Generic;

namespace pruebatecnica.Models;

public partial class Usuario
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public int? IdRol { get; set; }

    public string? Correo { get; set; }

    public string? Contraseña { get; set; }

    public virtual Role? IdRolNavigation { get; set; }

    public virtual ICollection<Notifiacione> Notifiaciones { get; set; } = new List<Notifiacione>();

    public virtual ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
