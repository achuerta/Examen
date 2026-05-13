using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace Shared.Entities;

public class Examen
{
    [Key]
    public int IdExamen { get; set; }

    [DisplayName("Nombre")]
    [MaxLength(255, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    public string Nombre { get; set; } = null!;

    [DisplayName("Descripcion")]
    [MaxLength(255, ErrorMessage = "El campo {0} no puede tener más de {1} caracteres")]
    [Required(ErrorMessage = "El campo {0} es obligatorio")]
    public string Descripcion { get; set; } = null!;
}
