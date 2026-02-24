using System.Text.Json.Serialization;

namespace AutoServiceApi.Models;

public class WorkShift
{
    public int Id { get; set; }

    public int MechanicId { get; set; }

    [JsonIgnore] // pārrauj User <-> WorkShifts ciklu JSON
    public User? Mechanic { get; set; }

    public DateTime StartTime { get; set; }
    public DateTime EndTime { get; set; }
}