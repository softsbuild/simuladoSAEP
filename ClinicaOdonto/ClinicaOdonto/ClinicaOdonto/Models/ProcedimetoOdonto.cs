using System;
using System.Collections.Generic;

namespace ClinicaOdonto.Models;

public partial class ProcedimetoOdonto
{
    public int Codigo { get; set; }

    public string Nome { get; set; } = null!;

    public string Tipo { get; set; } = null!;

    public virtual ICollection<AgendaConsulta> AgendaConsulta { get; set; } = new List<AgendaConsulta>();
}
