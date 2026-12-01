
using System.ComponentModel.DataAnnotations;

namespace Vehiculo3capasBM.Models

{
    public class Vehiculo
    {

        public int Id { get; set; }
        [Required (ErrorMessage = "Placa incorrecta")]
        [StringLength (8, MinimumLength = 8, ErrorMessage = "Se requieren 7 u 8 digitos")]
        public string Placa { get; set; } = string.Empty;
        [Required (ErrorMessage = "ingrese una marca valida")]
        public string Make { get; set; } = string.Empty;
        [Required (ErrorMessage = "ingrese un modelo valido")]
        public string Model { get; set; } = string.Empty;
        [Range (0, int.MaxValue)]
        public int Yr { get; set; }
        [Range (0, int.MaxValue)]
        public int Km { get; set; }

    }
}
