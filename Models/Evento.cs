using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Eventos.Models;

public partial class Evento
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre del evento es obligatorio.")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
    [Display(Name = "Nombre del Evento")]
    public string Nombre { get; set; } = null!;

    [Required(ErrorMessage = "La fecha y hora son obligatorias.")]
    [Display(Name = "Fecha y Hora")]
    public DateTime Fecha { get; set; }

    [Required(ErrorMessage = "El lugar es obligatorio.")]
    [StringLength(150, ErrorMessage = "El lugar no puede exceder los 150 caracteres.")]
    public string Lugar { get; set; } = null!;

    [Required(ErrorMessage = "Debes especificar la capacidad máxima.")]
    [Range(1, 10000, ErrorMessage = "La capacidad debe ser mayor a 0.")]
    [Display(Name = "Capacidad Máxima")]
    public int CapacidadMaxima { get; set; }

    public string Estado { get; set; } = null!;

    public bool? Status { get; set; }

    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();
}
