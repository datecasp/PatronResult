namespace PatronResult.Models;
public record DtoEjemplo
{
    public string NombreCompleto { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;

    public DtoEjemplo(string nombreCompleto, string descripcion)
    {
        NombreCompleto = nombreCompleto;
        Descripcion = descripcion;
    }

    public DtoEjemplo() { }
}