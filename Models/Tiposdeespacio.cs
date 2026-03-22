using System;
using System.Collections.Generic;

namespace pruebatecnica.Models;

public partial class Tiposdeespacio
{
    public int Id { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Espacio> Espacios { get; set; } = new List<Espacio>();
}
