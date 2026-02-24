using System.ComponentModel.DataAnnotations;

namespace AutoServiceApi.DTOs;

public record CreateWorkShiftDto(DateTime StartTime, DateTime EndTime);
