using AutoMapper;
using DogsHouseService.Contracts;
using DogsHouseService.Data;
using DogsHouseService.Model;
using DogsHouseService.Model.DTOs;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Expressions;

namespace DogsHouseService.Services
{
    public class DogService : IDogService
    {
        private readonly DogsHouseServiceDbContext _dbContext;
        public IMapper _mapper;
        public DogService(DogsHouseServiceDbContext dbContext, IMapper mapper)
        {
            _dbContext = dbContext;
            _mapper = mapper;
        }
        public async Task<IEnumerable<Dog>> GetAllDogs(string? attribute, string? order, int? pageNumber, int? pageSize)
        {
            // All dogs from database
            IQueryable<Dog> dogsQuery = _dbContext.Dogs;

            // Apply sorting based on order parameter
            if (order?.ToLower() == "descending")
            {
                dogsQuery = dogsQuery.OrderByDescending(GetSortProperty(attribute));
            }
            else
            {
                // Sort in ascending order (default) by specified attribute
                dogsQuery = dogsQuery.OrderBy(GetSortProperty(attribute));
            }

            // Apply pagination if both parameters are provided
            if (pageNumber.HasValue && pageSize.HasValue)
            {
                // Calculate how many records to skip based on page number
                int skipCount = (pageNumber.Value - 1) * pageSize.Value;

                // Skip records and take only the requested page size
                dogsQuery = dogsQuery.Skip(skipCount).Take(pageSize.Value);
            }
            // Execute query and return results
            var dogs = await dogsQuery.ToListAsync();
            return dogs;
        }
        public async Task AddDog(DogAddDto dogDto)
        {
            // Map DTO to Dog entity using AutoMapper
            var dog = _mapper.Map<Dog>(dogDto);

            // Add new dog to database context
            await _dbContext.AddAsync(dog);
            await _dbContext.SaveChangesAsync();
        }
        private static Expression<Func<Dog, object>> GetSortProperty(string? attribute)
        {
            return attribute?.ToLower() switch
            {
                // Use pattern matching to return correct property selector
                "name" => dog => dog.Name,                  // Sort by dog name
                "tail_length" => dog => dog.TailLength,     // Sort by tail length
                "weight" => dog => dog.Weight,              // Sort by weight
                _ => dog => dog.Name                        // Default: sort by name
            };
        }
    }
}