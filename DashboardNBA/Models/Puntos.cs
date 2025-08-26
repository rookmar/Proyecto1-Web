using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardNBA.Models
{
    public class Puntos
    {
        [Key]
        public int PuntosID { get; set; }

        public int PartidoID { get; set; }
        public int EquipoID { get; set; }

        [Required]
        public int Cantidad { get; set; }

        public string? Observacion { get; set; }

        public int Tipo { get; set; } = 1;

        // Navegaciones
        [ForeignKey("PartidoID")]
        public virtual Partido Partido { get; set; }

        [ForeignKey("EquipoID")]
        public virtual Equipo Equipo { get; set; }
    }
}
