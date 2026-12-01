using System.ComponentModel.DataAnnotations;

namespace Vehiculo3capasBM.Models;

public class Mantenimiento
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un vehículo.")]
    public int IdVehiculo { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona un tipo de mantenimiento.")]
    public int IdTipoMantenimiento { get; set; }

    [Required(ErrorMessage = "Indica la fecha del mantenimiento.")]
    [DataType(DataType.Date)]
    public DateTime? Fecha { get; set; }

    [Required(ErrorMessage = "Indica la hora del mantenimiento.")]
    [DataType(DataType.Time)]
    public TimeSpan? Hora { get; set; }

    [Required(ErrorMessage = "Indica el kilometraje.")]
    [Range(0, int.MaxValue, ErrorMessage = "El kilometraje no puede ser negativo.")]
    public int? Kilometraje { get; set; }

    [Required(ErrorMessage = "Selecciona el estado.")]
    [StringLength(30)]
    public string Estado { get; set; } = "Pendiente";

    [StringLength(500, ErrorMessage = "Las observaciones no pueden superar 500 caracteres.")]
    public string? Observaciones { get; set; }

    public string? PlacaVehiculo { get; set; }
    public string? TipoNombre { get; set; }

    public static IReadOnlyList<string> Estados { get; } = ["Pendiente", "En proceso", "Completado"];
}
