
using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Models
{
public class Reserva
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string ClienteNombre { get; set; } = string.Empty;

    [Phone]
    [MaxLength(25)]
    public string ClienteTelefono { get; set; } = string.Empty;

    [MaxLength(180)]
    public string DireccionEntrega { get; set; } = string.Empty;

    [Range(0, 9999)]
    public decimal PesoEstimadoKg { get; set; }

    [Range(0, 9999)]
    public int CantidadPrendas { get; set; }

    public DateTime FechaRecepcion { get; set; }

    public DateTime FechaEntregaProgramada { get; set; }

    public DateTime? FechaEntregaReal { get; set; }

    [MaxLength(500)]
    public string Observaciones { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string Estado { get; set; } = "Pendiente";

    [Required]
    [MaxLength(20)]
    public string EstadoPago { get; set; } = "Pendiente";

    public bool RecojoDomicilio { get; set; } = false;

    [Range(0, 999999)]
    public decimal TotalEstimado { get; set; }

    public DateTime FechaCreacion { get; set; } = DateTime.Now;

    public int UsuarioId { get; set; }

    public Usuario Usuario { get; set; } = null!;

    public int ServicioId { get; set; }

    public Servicio Servicio { get; set; } = null!;
    
}
}