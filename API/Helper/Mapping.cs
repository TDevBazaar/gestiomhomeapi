using API.Dtos;
using AutoMapper;
using Core.Model;

namespace API.Helper
{
    public class Mapping : Profile
    {
        public Mapping()
        {
            // Negocio mappings
            CreateMap<Negocio, NegocioDto>().ReverseMap();
            CreateMap<NegocioCreateDto, Negocio>();

            // Casa mappings
            CreateMap<Casa, CasaDto>().ReverseMap();
            CreateMap<CasaCreateDto, Casa>();

            // Gasto mappings
            CreateMap<Gasto, GastoDto>().ReverseMap();
            CreateMap<GastoCreateDto, Gasto>();
            
            // Adjunto mappings
            CreateMap<Adjunto, AdjuntoDto>().ReverseMap();

            // Observacion mappings
            CreateMap<Observacion, ObservacionDto>().ReverseMap();
            CreateMap<ObservacionCreateDto, Observacion>();

            // Usuario mappings
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
        }
    }
}
