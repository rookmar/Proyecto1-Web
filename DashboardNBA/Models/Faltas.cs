using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardNBA.Models
{
    public class Faltas
    {
        [Key]
        public int FaltasID { get; set; }

        public int PartidoID { get; set; }
        public int EquipoID { get; set; }

        [Required]
        public int Cantidad { get; set; }

        public string? Tipo { get; set; }

        // Navegaciones
        [ForeignKey("PartidoID")]
        public virtual Partido Partido { get; set; }

        [ForeignKey("EquipoID")]
        public virtual Equipo Equipo { get; set; }
    }
}

