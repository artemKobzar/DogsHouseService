using AutoMapper;
using DogsHouseService.Data;
using DogsHouseService.Model;
using DogsHouseService.Model.DTOs;
using DogsHouseService.Services;
using Microsoft.EntityFrameworkCore;


namespace DogsHouseService.Tests
{
    public class DogServiceTests
    {
        private readonly IMapper _mapper;
        public DogServiceTests()
        {
            // Configure AutoMapper manually for testing
            var config = new MapperConfiguration(cfg =>
            {
                cfg.CreateMap<DogAddDto, Dog>();
            });
            _mapper = config.CreateMapper();
        }
        [Fact]
        public async Task AddDog_ShouldAddDog_WhenNameIsUnique()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<DogsHouseServiceDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new DogsHouseServiceDbContext(options);

            var dogService = new DogService(context, _mapper);

            var dogDto = new DogAddDto
            {
                Name = "Buddy",
                Color = "Brown",
                TailLength = 10,
                Weight = 25
            };

            //Act
            await dogService.AddDog(dogDto);

            //Assert
            var dogInDb = await context.Dogs.FirstOrDefaultAsync(d => d.Name == "Buddy");
            Assert.NotNull(dogInDb);
            Assert.Equal("Buddy", dogInDb.Name);
            Assert.Equal("Brown", dogInDb.Color);
            Assert.Equal(10, dogInDb.TailLength);
            Assert.Equal(25, dogInDb.Weight);
        }
        [Fact]
        public async Task AddDog_ShouldThrowException_WhenNameAlreadyExists()
        {
            //Arrange
            var options = new DbContextOptionsBuilder<DogsHouseServiceDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;
            using var context = new DogsHouseServiceDbContext(options);

            var dogService = new DogService(context, _mapper);

            // Add existing dog
            context.Dogs.Add(new Dog { 
                Name = "Buddy",
                Color = "Brown",
                TailLength = 10,
                Weight = 25
            });
            await context.SaveChangesAsync();

            var dogDto = new DogAddDto
            {
                Name = "Buddy",
                Color = "Brown",
                TailLength = 10,
                Weight = 25
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => dogService.AddDog(dogDto));
        }
        [Fact]
        public async Task GetAllDogs_ShouldReturnAllDogs_WhenNoPagingOrSorting()
        {
            using var context = CreateInMemoryContext();
            var service = new DogService(context, _mapper);

            var result = await service.GetAllDogs(null, null, null, null);

            Assert.Equal(3, result.Count());
        }
        [Fact]
        public async Task GetAllDogs_ShouldReturnDogsSortedByNameAscending()
        {
            using var context = CreateInMemoryContext();
            var service = new DogService(context, _mapper);

            var result = await service.GetAllDogs("name", "ascending", null, null);
            var names = result.Select(d => d.Name).ToList();

            Assert.Equal(new[] { "Buddy", "Charlie", "Rocky" }, names);
        }

        [Fact]
        public async Task GetAllDogs_ShouldReturnDogsSortedByNameDescending()
        {
            using var context = CreateInMemoryContext();
            var service = new DogService(context, _mapper);

            var result = await service.GetAllDogs("name", "descending", null, null);
            var names = result.Select(d => d.Name).ToList();

            Assert.Equal(new[] { "Rocky", "Charlie", "Buddy" }, names);
        }
        [Fact]
        public async Task GetAllDogs_ShouldReturnPagedResults()
        {
            using var context = CreateInMemoryContext();
            var service = new DogService(context, _mapper);

            // page 2, 1 item per page => should skip 1, take 1 (i.e., 2nd alphabetical dog)
            var result = await service.GetAllDogs("name", "ascending", 2, 1);
            var dog = result.First();

            Assert.Single(result);
            Assert.Equal("Charlie", dog.Name);
        }
        private DogsHouseServiceDbContext CreateInMemoryContext()
        {
            var options = new DbContextOptionsBuilder<DogsHouseServiceDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            var context = new DogsHouseServiceDbContext(options);
            context.Dogs.AddRange(
                new Dog { Id = Guid.NewGuid(), Name = "Charlie", Color = "Black", TailLength = 10, Weight = 20 },
                new Dog { Id = Guid.NewGuid(), Name = "Buddy", Color = "Brown", TailLength = 12, Weight = 25 },
                new Dog { Id = Guid.NewGuid(), Name = "Rocky", Color = "White", TailLength = 8, Weight = 15 }
            );
            context.SaveChanges();
            return context;
        }


    }
}
