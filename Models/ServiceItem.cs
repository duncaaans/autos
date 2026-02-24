using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AutoServiceApi.Models;

public class ServiceItem
{
    public int Id { get; set; }

    [Required] public string Name { get; set; } = string.Empty;
    [Range(5, 480)] public int DurationMinutes { get; set; } = 60;

    [Range(0, 999999)]
    public decimal Price { get; set; }

    public string? Description { get; set; }

    [JsonIgnore] // pārrauj ServiceItem <-> Appointments ciklu JSON
    public List<Appointment> Appointments { get; set; } = new();
}



