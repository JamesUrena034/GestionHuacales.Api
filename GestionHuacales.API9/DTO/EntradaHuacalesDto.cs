namespace GestionHuacales.API9.DTO;

public class EntradaHuacalesDto
{
    public string NombreCliente { get; set; }
    public EntradaHuacalesDetalleDto[] Huacales { get; set; } = [];
}
