using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionesHuacales.Models;

public class EntradasHuacalesDetalles
{
    [Key]
    public int DetalleId { get; set; }

    public int EntradaId { get; set; }

    public int TipoId { get; set; }

    [Required(ErrorMessage = "La cantidad es obligatoria")]
    [Range(1, int.MaxValue, ErrorMessage = "Debe introducir una cantidad válida")]
    public int Cantidad { get; set; }

    [Required(ErrorMessage = "El precio es obligatorio")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Debe introducir un precio válido")]
    public decimal Precio { get; set; }

    [ForeignKey("EntradaId")]
    [InverseProperty("EntradaHuacalesDetalles")]
    public virtual EntradasHuacales EntradaHuacales { get; set; } = null!;

    [ForeignKey("TipoId")]
    [InverseProperty("EntradasHuacalesDetalles")]
    public virtual TiposHuacales TipoHuacales { get; set; } = null!;
}
