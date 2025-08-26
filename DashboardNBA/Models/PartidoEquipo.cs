using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardNBA.Models
{
    public class PartidoEquipo
    {
        [Key]
        public int PartidoEquipoID { get; set; }

        public int PartidoID { get; set; }
        public int EquipoID { get; set; }

        // Navegaciones
        [ForeignKey("PartidoID")]
        public virtual Partido Partido { get; set; }

        [ForeignKey("EquipoID")]
        public virtual Equipo Equipo { get; set; }
    }
}
