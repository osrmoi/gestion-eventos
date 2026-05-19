using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Eventos.Models;

public partial class Participante
{
    public int Id { get; set; }

    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [StringLength(150, MinimumLength = 5, ErrorMessage = "Ingresa un nombre válido (mínimo 5 caracteres).")]
    [Display(Name = "Nombre Completo")]
    public string NombreCompleto { get; set; } = null!;

    [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
    [EmailAddress(ErrorMessage = "El formato del correo no es válido.")]
    [StringLength(100)]
    [Display(Name = "Correo Electrónico")]
    public string Email { get; set; } = null!;

    [Phone(ErrorMessage = "El formato del teléfono no es válido.")]
    [StringLength(20)]
    [Display(Name = "Teléfono")]
    public string? Telefono { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public bool? Status { get; set; }

    public virtual ICollection<Inscripcione> Inscripciones { get; set; } = new List<Inscripcione>();
}
