using DogsHouseService.Data;
using DogsHouseService.Model.DTOs;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace DogsHouseService.Model.Validators
{
    public class DogValidator: AbstractValidator<DogAddDto>
    {
        private readonly DogsHouseServiceDbContext _dbContext;
        public DogValidator(DogsHouseServiceDbContext dbContext) 
        {
            _dbContext = dbContext;

            // Validation rules
            RuleFor(d => d.Name).NotEmpty().WithMessage("{PropertyName} shouldn't be empty!").Length(1, 100)
                .WithMessage("Name must not exceed 100 characters");
            RuleFor(d => d.Name).MustAsync(IsDogNameUnique)
                .WithMessage("A dog with this name already exists.");
            RuleFor(d => d.Color).NotEmpty().WithMessage("{PropertyName} shouldn't be empty!").Length(1, 50)
                .WithMessage("Color must not exceed 50 characters");
            RuleFor(d => d.TailLength).GreaterThan(0).WithMessage("{PropertyName} should be greater than 0").NotNull().WithMessage("{PropertyName} shouldn't be null");
            RuleFor(d => d.Weight).GreaterThan(0).WithMessage("{PropertyName} should be greater than 0").NotNull().WithMessage("{PropertyName} shouldn't be null");
        }

        // Checks if a dog name is unique in the database
        private async Task<bool> IsDogNameUnique(string name, CancellationToken cancellationToken)
        {
            // Returns TRUE if NO dog with this name exists (validation passes)
            // Returns FALSE if a dog with this name exists (validation fails)
            return !await _dbContext.Dogs.AnyAsync(d => d.Name == name, cancellationToken);
        }
    }
}

