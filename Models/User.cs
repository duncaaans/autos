using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AutoServiceApi.Models;

public class User
{
    public int Id { get; set; }

    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [JsonIgnore] // ⛔ nekad neatdod ārā
    public string PasswordHash { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "Customer"; // Customer | Mechanic | Admin

    // Lai nebūtu JSON ciklu: ignorējam kolekcijas.
    // EF Core tās joprojām lietos normāli.
    [JsonIgnore] public List<Vehicle> Vehicles { get; set; } = new();
    [JsonIgnore] public List<Appointment> AppointmentsAsCustomer { get; set; } = new();
    [JsonIgnore] public List<Appointment> AppointmentsAsMechanic { get; set; } = new();
    [JsonIgnore] public List<WorkShift> WorkShifts { get; set; } = new();
}