using System.ComponentModel.DataAnnotations;

namespace Vehiculo3capasBM.Models;

public class TipoMantenimiento
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(300)]
    public string? Descripcion { get; set; }
}
