using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using DashboardNBA.Data;
using DashboardNBA.Models;

namespace DashboardNBA.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PartidoController : ControllerBase
    {
        private readonly AppDbContext _context;
        private const int PartidoFijoId = 1; 

        public PartidoController(AppDbContext context)
        {
            _context = context;
        }

        // 1) Crear un partido nuevo (solo si no existe)
        [HttpPost("crear")]
        public async Task<IActionResult> CrearPartido([FromBody] string estado = "programado")
        {
            var existente = await _context.Partidos.FindAsync(PartidoFijoId);
            if (existente != null)
                return BadRequest(new { mensaje = "El partido con ID 1 ya existe" });

            var partido = new Partido
            {
                PartidoID = PartidoFijoId,
                Estado = estado,
                Cuarto_Actual = 1,
                Tiempo_Restante = new TimeSpan(0, 10, 0)
            };

            _context.Partidos.Add(partido);
            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Partido creado", partido });
        }

        // 2) Registrar puntos
        [HttpPost("puntos")]
        public async Task<IActionResult> RegistrarPuntos(int equipoId, byte cantidad, string? observacion = null)
        {
            var minuto = DateTime.Now.TimeOfDay;

            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_RegistrarPuntos @PartidoID, @EquipoID, @Cantidad, @Minuto, @Observacion",
                    new SqlParameter("@PartidoID", PartidoFijoId),
                    new SqlParameter("@EquipoID", equipoId),
                    new SqlParameter("@Cantidad", cantidad),
                    new SqlParameter("@Minuto", minuto),
                    new SqlParameter("@Observacion", (object?)observacion ?? DBNull.Value)
                );

                return Ok(new { mensaje = "Puntos registrados" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // 3) Registrar falta
        [HttpPost("faltas")]
        public async Task<IActionResult> RegistrarFalta(int equipoId, byte cantidad = 1)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_RegistrarFalta @PartidoID, @EquipoID, @Cantidad",
                    new SqlParameter("@PartidoID", PartidoFijoId),
                    new SqlParameter("@EquipoID", equipoId),
                    new SqlParameter("@Cantidad", cantidad)
                );

                return Ok(new { mensaje = "Falta registrada" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, detalle = ex.StackTrace });
            }
        }

        // 4) Actualizar tiempo/cuarto
        [HttpPut("tiempo")]
        public async Task<IActionResult> ActualizarTiempo(byte cuarto, string tiempoRestante)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_ActualizarTiempo @PartidoID, @Cuarto, @TiempoRestante",
                    new SqlParameter("@PartidoID", PartidoFijoId),
                    new SqlParameter("@Cuarto", cuarto),
                    new SqlParameter("@TiempoRestante", TimeSpan.Parse(tiempoRestante))
                );

                return Ok(new { mensaje = "Tiempo actualizado" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }

        // 5) Ver estado actual del partido
        [HttpGet("estado")]
        public async Task<IActionResult> VerEstadoSimplificado()
        {
            var partido = await _context.Partidos
                .Include(p => p.Puntos)
                .Include(p => p.Faltas)
                .FirstOrDefaultAsync(p => p.PartidoID == PartidoFijoId);

            if (partido == null)
                return NotFound(new { mensaje = "Partido no encontrado" });

            var puntosLocal = partido.Puntos.Where(pt => pt.EquipoID == 1).Sum(pt => (int?)pt.Cantidad) ?? 0;
            var puntosVisitante = partido.Puntos.Where(pt => pt.EquipoID == 2).Sum(pt => (int?)pt.Cantidad) ?? 0;

            var faltasLocal = partido.Faltas.Where(f => f.EquipoID == 1).Sum(f => (int?)f.Cantidad) ?? 0;
            var faltasVisitante = partido.Faltas.Where(f => f.EquipoID == 2).Sum(f => (int?)f.Cantidad) ?? 0;

            return Ok(new
            {
                partido.PartidoID,
                partido.Fecha,
                partido.Estado,
                partido.Cuarto_Actual,
                Tiempo_Restante = partido.Tiempo_Restante.ToString(@"hh\:mm\:ss"),
                EquipoLocal = "Local",
                EquipoVisitante = "Visitante",
                PuntosLocal = puntosLocal,
                PuntosVisitante = puntosVisitante,
                FaltasLocal = faltasLocal,
                FaltasVisitante = faltasVisitante
            });
        }

        // 6) Restar puntos
        [HttpPost("restarPuntos")]
        public async Task<IActionResult> RestarPuntos(int equipoId, byte cantidad = 1)
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_RestarPuntos @PartidoID, @EquipoID, @Cantidad",
                    new SqlParameter("@PartidoID", PartidoFijoId),
                    new SqlParameter("@EquipoID", equipoId),
                    new SqlParameter("@Cantidad", cantidad)
                );

                return Ok(new { mensaje = "Puntos restados" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, detalle = ex.StackTrace });
            }
        }

        // 7) Restaurar estado del partido
        [HttpPost("restaurar")]
        public async Task<IActionResult> RestaurarEstado()
        {
            try
            {
                await _context.Database.ExecuteSqlRawAsync(
                    "EXEC sp_RestaurarEstadoPartido @PartidoID",
                    new SqlParameter("@PartidoID", PartidoFijoId)
                );

                return Ok(new { mensaje = "Estado del partido restaurado" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message, detalle = ex.StackTrace });
            }
        }

        // 8) Reiniciar partido completo
        [HttpPut("reiniciar")]
        public async Task<IActionResult> ReiniciarPartido()
        {
            var partido = await _context.Partidos
                .Include(p => p.Puntos)
                .Include(p => p.Faltas)
                .FirstOrDefaultAsync(p => p.PartidoID == PartidoFijoId);

            if (partido == null)
                return NotFound(new { mensaje = "Partido no encontrado" });

            partido.Cuarto_Actual = 1;
            partido.Tiempo_Restante = new TimeSpan(0, 10, 0);
            partido.Estado = "programado";

            // Eliminar puntos y faltas
            _context.Puntos.RemoveRange(partido.Puntos);
            _context.Faltas.RemoveRange(partido.Faltas);

            await _context.SaveChangesAsync();

            return Ok(new { mensaje = "Partido reiniciado", partido });
        }

        // 9) Avanzar al siguiente cuarto
        [HttpPost("cuarto/siguiente")]
        public async Task<IActionResult> AvanzarCuarto()
        {
            var partido = await _context.Partidos.FindAsync(PartidoFijoId);
            if (partido == null)
                return NotFound(new { mensaje = "Partido no encontrado" });

            if (partido.Cuarto_Actual < 4)
            {
                partido.Cuarto_Actual++;
                partido.Tiempo_Restante = new TimeSpan(0, 10, 0);
                await _context.SaveChangesAsync();
                return Ok(new { mensaje = $"Avanzado al cuarto {partido.Cuarto_Actual}" });
            }
            else
            {
                return BadRequest(new { mensaje = "El partido ya terminó" });
            }
        }
    }
}
