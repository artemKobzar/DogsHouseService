using DogsHouseService.Model;
using DogsHouseService.Model.DTOs;

namespace DogsHouseService.Contracts
{
    public interface IDogService
    {
        Task AddDog(DogAddDto dog);
        Task<IEnumerable<Dog>> GetAllDogs(string? attribute, string? order, int? pageNumber, int? pageSize);
    }
}