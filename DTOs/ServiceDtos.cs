using System.ComponentModel.DataAnnotations;

namespace AutoServiceApi.DTOs;

public record CreateServiceDto(
    [Required] string Name,
    [Range(5, 480)] int DurationMinutes,
    [Range(0, 999999)] decimal Price,
    string? Description
);
