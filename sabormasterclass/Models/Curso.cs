using System;
using System.Collections.Generic;

namespace sabormasterclass.Models;

public partial class Curso
{
    public int IdCurso { get; set; }

    public string? Duracion { get; set; }

    public string? NumeroCurso { get; set; }

    public string? Nombre { get; set; }

    public string Detalle { get; set; } = null!;

    public double? Costo { get; set; }

    public string? NivelAprendizaje { get; set; }

    public int CategoriaIdCategoria { get; set; }

    public int? Categoria { get; set; }

    public virtual Categorium CategoriaIdCategoriaNavigation { get; set; } = null!;

    public virtual ICollection<HistorialCurso> HistorialCursos { get; set; } = new List<HistorialCurso>();

    public virtual ICollection<Pago> PagoIdPagos { get; set; } = new List<Pago>();

    public virtual ICollection<Tutor> TutorIdTutors { get; set; } = new List<Tutor>();
}
