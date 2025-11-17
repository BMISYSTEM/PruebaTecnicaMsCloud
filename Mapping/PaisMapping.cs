using AutoMapper;
using PruebaTecnica.Model;
using PruebaTecnica.Model.Dtos;

namespace PruebaTecnica.Mapping
{
    public class PaisMapping : Profile
    {
        public PaisMapping()
        {
            CreateMap<Pais, PaisDto>().ReverseMap();
            CreateMap<Pais, PaisCreateDto>().ReverseMap();
        }
    }
}
