using AutoMapper;
using PatronResult.Models;

namespace PatronResult.Shared.AutomapperProfiles;

public class EntidadEjemploProfile : Profile
{
    public EntidadEjemploProfile() 
    {
        CreateMap<EntidadEjemplo, DtoEjemplo>()
            .ForMember(dest => dest.NombreCompleto, opt =>
                opt.MapFrom(src => $"{src.Nombre} {src.Apellido}"))
            .ForMember(dest => dest.Descripcion, opt =>
                opt.MapFrom(src => src.Descripcion));
    }
}
