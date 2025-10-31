using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DogsHouseService.Model.DTOs;
using DogsHouseService.Model.Validators;
using FluentValidation.TestHelper;

namespace DogsHouseService.Tests
{
    public class DogValidatorTests
    {
        private readonly DogValidator _validator;
        public DogValidatorTests()
        {
            _validator = new DogValidator();
        }
        [Fact]
        public void Should_HaveError_WhenNameIsEmpty()
        {
            // Arrange
            var dogDto = new DogAddDto { Name = "", Color = "Brown", TailLength = 10, Weight = 15 };

            // Act
            var result = _validator.Validate(dogDto);

            // Assert
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Name" && e.ErrorMessage.Contains("empty"));
        }
        [Fact]
        public void Should_HaveError_WhenColorIsEmpty()
        {
            var dogDto = new DogAddDto { Name = "Buddy", Color = "", TailLength = 10, Weight = 15 };

            var result = _validator.Validate(dogDto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Color" && e.ErrorMessage.Contains("empty"));
        }
        [Fact]
        public void Should_HaveError_WhenTailLengthIsZero()
        {
            var dogDto = new DogAddDto { Name = "Buddy", Color = "Brown", TailLength = 0, Weight = 10 };

            var result = _validator.Validate(dogDto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "TailLength");
        }
        [Fact]
        public void Should_HaveError_WhenWeightIsZero()
        {
            var dogDto = new DogAddDto { Name = "Buddy", Color = "Brown", TailLength = 10, Weight = 0 };

            var result = _validator.Validate(dogDto);

            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == "Weight");
        }
        [Fact]
        public void Should_NotHaveErrors_WhenDtoIsValid()
        {
            var dto = new DogAddDto
            {
                Name = "Buddy",
                Color = "Brown",
                TailLength = 10,
                Weight = 25
            };

            var result = _validator.Validate(dto);

            Assert.True(result.IsValid);
            Assert.Empty(result.Errors);
        }
    }
}
