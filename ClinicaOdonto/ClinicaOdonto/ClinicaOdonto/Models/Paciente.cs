using System;
using System.Collections.Generic;

namespace ClinicaOdonto.Models;

public partial class Paciente
{
    public int Codigo { get; set; }

    public string Nome { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Telefone { get; set; } = null!;

    public DateOnly DataNascimento { get; set; }

    public string Cpf { get; set; } = null!;

    public virtual ICollection<AgendaConsulta> AgendaConsulta { get; set; } = new List<AgendaConsulta>();
}
