using System.Text.Json.Serialization;

namespace AutoServiceApi.Models
{
    public class Vehicle
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        public string Make { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public int Year { get; set; }
        public string PlateNumber { get; set; } = string.Empty;

        [JsonIgnore] // pārrauj User <-> Vehicles ciklu JSON
        public User User { get; set; } = null!;

        [JsonIgnore] // pārrauj Vehicle <-> Appointments ciklu JSON
        public List<Appointment> Appointments { get; set; } = new();
    }
}