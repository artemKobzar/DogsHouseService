using DogsHouseService.Contracts;
using DogsHouseService.Model;
using DogsHouseService.Model.DTOs;
using DogsHouseService.Model.Validators;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DogsHouseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DogsServiceController : ControllerBase
    {
        private readonly IDogService _dogService;
        private readonly IValidator<DogAddDto> _validator;
        public DogsServiceController(IDogService dogService, IValidator<DogAddDto> validator)
        {
            _dogService = dogService;
            _validator = validator;
        }

        [HttpGet("/dogs")]
        public async Task<IActionResult> GetAllDogs(string? attribute, string? order, int? pageNumber, int? pageSize)
        {
            // Retrieve dogs from service with applied filters
            var dogs = await _dogService.GetAllDogs(attribute, order, pageNumber, pageSize);
            return Ok(dogs);
        }
        [HttpPost("/dog")]
        public async Task<IActionResult> AddDog([FromBody] DogAddDto dogDto)
        {
            // Validate the incoming dog data using FluentValidation
            var validationResult = await _validator.ValidateAsync(dogDto);

            // Check if validation failed
            if (!validationResult.IsValid)
            {
                // Return 400 Bad Request with validation errors
                return BadRequest(new
                {
                    message = "Validation failed",
                    errors = validationResult.Errors.Select(e => new
                    {
                        field = e.PropertyName,
                        error = e.ErrorMessage
                    })
                });
            }

            // Add dog to database through service layer
            await _dogService.AddDog(dogDto);

            return CreatedAtAction(nameof(GetAllDogs), new { name = dogDto.Name }, dogDto);
        }
    }
}