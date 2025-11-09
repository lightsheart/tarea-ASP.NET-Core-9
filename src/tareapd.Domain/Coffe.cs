
namespace tareapd.Domain;

public class Coffe : BaseEntidad
{
    public required string Name { get; set; }
    
    public string? Descripcion { get; set; }
    
    public decimal Precio { get; set; }
    
    public int CategoriaId { get; set; }
    
    public string? Imagen { get; set;}

}
