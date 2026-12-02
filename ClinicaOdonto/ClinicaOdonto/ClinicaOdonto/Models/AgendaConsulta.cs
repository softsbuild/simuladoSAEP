using System;
using System.Collections.Generic;

namespace ClinicaOdonto.Models;

public partial class AgendaConsulta
{
    public int Codigo { get; set; }

    public string Status { get; set; } = null!;

    public string Descricao { get; set; } = null!;

    public DateTime DataConsulta { get; set; }

    public int CodigoProcedimento { get; set; }

    public int CodigoPaciente { get; set; }

    public virtual Paciente ?CodigoPacienteNavigation { get; set; } 

    public virtual ProcedimetoOdonto ?CodigoProcedimentoNavigation { get; set; } 
}
