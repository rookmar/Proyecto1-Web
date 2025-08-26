using System.ComponentModel.DataAnnotations;
using System;
using System.Collections.Generic;

namespace DashboardNBA.Models
{
    public class Partido
    {
        [Key]
        public int PartidoID { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "programado";

        public byte Cuarto_Actual { get; set; } = 1;

        public TimeSpan Tiempo_Restante { get; set; } = new TimeSpan(0, 10, 0);

        // Puntos y faltas
        public virtual ICollection<Puntos> Puntos { get; set; } = new List<Puntos>();
        public virtual ICollection<Faltas> Faltas { get; set; } = new List<Faltas>();

        // Equipos participantes (muchos a muchos)
        public virtual ICollection<PartidoEquipo> Equipos { get; set; } = new List<PartidoEquipo>();
    }
}

