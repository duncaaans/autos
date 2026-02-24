using System.ComponentModel.DataAnnotations;

namespace AutoServiceApi.DTOs;

public record CreateVehicleDto(
    [Required] string Make,
    [Required] string Model,
    [Range(1950, 2100)] int Year,
    [Required] string PlateNumber
);
