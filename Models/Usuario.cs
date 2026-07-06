using System.ComponentModel.DataAnnotations;

namespace Lavanderia.Models
{
public class Usuario
{
    public int Id { get; set; }

    [Required]
    [MaxLength(120)]
    public string Nombre { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Apellido { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    [MaxLength(180)]
    public string Correo { get; set; } = string.Empty;

    [Phone]
    [MaxLength(25)]
    public string Telefono { get; set; } = string.Empty;

    [MaxLength(180)]
    public string Direccion { get; set; } = string.Empty;

    [Required]
    [MaxLength(30)]
    public string TipoUsuario { get; set; } = "Cliente";

    [MaxLength(30)]
    public string Documento { get; set; } = string.Empty;

    public DateTime FechaRegistro { get; set; } = DateTime.Now;

    [Range(0, int.MaxValue)]
    public int PuntosFidelidad { get; set; } = 0;

    public bool Activo { get; set; } = true;

    public ICollection<Reserva> Reservas { get; set; } = new List<Reserva>();
}
}