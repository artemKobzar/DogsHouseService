using AutoMapper;

namespace DogsHouseService.Model.DTOs
{
    public class MappingProfile: Profile
    {
        public MappingProfile() 
        {
            CreateMap<Dog, DogAddDto>().ReverseMap();
        }
    }
}
