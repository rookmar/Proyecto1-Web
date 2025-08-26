using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DashboardNBA.Models;

public class Jugador
{
    [Key]
    public int JugadorID { get; set; }

    [Required]
    [MaxLength(50)]
    public string Nombre { get; set; } = null!;

    [Required]
    public int EquipoID { get; set; }
    public Equipo Equipo { get; set; } = null!;

    // Relación con Puntos y Faltas
    public ICollection<Puntos> Puntos { get; set; } = new List<Puntos>();
    public ICollection<Faltas> Faltas { get; set; } = new List<Faltas>();
}
