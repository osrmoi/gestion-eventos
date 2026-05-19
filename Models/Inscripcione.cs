using System;
using System.Collections.Generic;

namespace Eventos.Models;

public partial class Inscripcione
{
    public int Id { get; set; }

    public int EventoId { get; set; }

    public int ParticipanteId { get; set; }

    public DateTime FechaInscripcion { get; set; }

    public bool? Asistio { get; set; }

    public bool? Status { get; set; }

    public virtual Evento Evento { get; set; } = null!;

    public virtual Participante Participante { get; set; } = null!;
}
