using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AutoServiceApi.Models;

public class Appointment
{
    public int Id { get; set; }

    public int UserId { get; set; }            // customer

    [JsonIgnore] // pārrauj User <-> AppointmentsAsCustomer ciklu JSON
    public User? User { get; set; }

    public int VehicleId { get; set; }

    [JsonIgnore] // pārrauj Vehicle <-> Appointments ciklu JSON
    public Vehicle? Vehicle { get; set; }

    public int ServiceItemId { get; set; }
    public ServiceItem? ServiceItem { get; set; }

    public int? MechanicId { get; set; }       // assigned mechanic

    [JsonIgnore] // pārrauj User <-> AppointmentsAsMechanic ciklu JSON
    public User? Mechanic { get; set; }

    public DateTime StartTime { get; set; }

    [Required]
    public string Status { get; set; } = "Booked"; // Booked | InProgress | Done | Canceled

    public string? Notes { get; set; }
}