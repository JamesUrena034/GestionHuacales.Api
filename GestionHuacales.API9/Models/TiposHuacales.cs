using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionesHuacales.Models;

public class TiposHuacales
{
    [Key]
    public int TipoId { get; set; }

    [Required(ErrorMessage = "La descripción es obligatoria")]
    public string Descripcion { get; set; } = string.Empty;

    [Required(ErrorMessage = "La existencia es obligatoria")]
    [Range(0, int.MaxValue, ErrorMessage = "La existencia debe ser mayor o igual a 0")]
    public int Existencia { get; set; }

    [InverseProperty("TipoHuacales")]
    public virtual ICollection<EntradasHuacalesDetalles> EntradasHuacalesDetalles { get; set; } = new List<EntradasHuacalesDetalles>();

}
