using System.ComponentModel.DataAnnotations;

namespace AutoServiceApi.DTOs;

public record AppointmentListItemDto(
    int Id,
    DateTime StartTime,
    string Status,
    int VehicleId,
    string PlateNumber,
    int ServiceItemId,
    string ServiceName,
    int? MechanicId
);

public record AssignMechanicDto([Range(1, int.MaxValue)] int MechanicId);

public record UpdateStatusDto([Required] string Status);

public record CreateAppointmentDto(
    [Range(1, int.MaxValue)] int VehicleId,
    [Range(1, int.MaxValue)] int ServiceItemId,
    DateTime StartTime,
    string? Notes
);
