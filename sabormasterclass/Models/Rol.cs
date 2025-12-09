using System;
using System.Collections.Generic;

namespace sabormasterclass.Models;

public partial class Rol
{
    public int IdRol { get; set; }

    public string? DescripcionRol { get; set; }

    public string DescripcionRol1 { get; set; } = null!;

    public virtual ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
