
using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Models
{
public class Servicio
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [MaxLength(300)]
    public string Descripcion { get; set; } = string.Empty;

    [Range(0, 999999)]
    public decimal PrecioBase { get; set; }

    [Range(0, 9999)]
    public decimal PrecioPorKg { get; set; }

    [Range(0, 240)]
    public int TiempoEstimadoHoras { get; set; }

    public bool IncluyePlanchado { get; set; } = false;

    public bool DisponibleDomicilio { get; set; } = false;

    public bool Activo { get; set; } = true;

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
}