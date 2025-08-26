using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace DashboardNBA.Models
{
    public class Equipo
    {
        [Key]
        public int EquipoID { get; set; }

        [Required]
        public string Nombre { get; set; }

        // Relación con Partidos (muchos a muchos a través de PartidoEquipo)
        public virtual ICollection<PartidoEquipo> Partidos { get; set; } = new List<PartidoEquipo>();

        public virtual ICollection<Puntos> Puntos { get; set; } = new List<Puntos>();
        public virtual ICollection<Faltas> Faltas { get; set; } = new List<Faltas>();
    }
}
