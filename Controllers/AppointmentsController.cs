using System.Security.Claims;
using AutoServiceApi.Data;
using AutoServiceApi.DTOs;
using AutoServiceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId() => int.Parse(User.FindFirstValue("userId")!);
    private string Role() => User.FindFirstValue(ClaimTypes.Role)!;

    /// <summary>Customer: savi pieraksti; Mechanic: piešķirtie; Admin: visi.</summary>
    [HttpGet]
    public async Task<ActionResult<List<Appointment>>> Get()
    {
        var uid = CurrentUserId();
        var role = Role();

        var q = db.Appointments
            .Include(a => a.Vehicle)
            .Include(a => a.ServiceItem)
            .Include(a => a.Mechanic)
            .AsQueryable();

        q = role switch
        {
            "Admin" => q,
            // Mechanic: redz visus pierakstus (lai redz pieejamo darbu)
            "Mechanic" => q, // .Where(a => a.MechanicId == uid),
            _ => q.Where(a => a.UserId == uid)
        };

        return Ok(await q.AsNoTracking().ToListAsync());
    }

    /// <summary>Customer izveido pierakstu.</summary>
    [Authorize(Roles = "Customer")]
    [HttpPost]
    public async Task<ActionResult<Appointment>> Create(CreateAppointmentDto dto)
    {
        var uid = CurrentUserId();

        var vehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.Id == dto.VehicleId && v.UserId == uid);
        if (vehicle is null) return BadRequest("Vehicle not found or not owned by you.");

        var service = await db.Services.FirstOrDefaultAsync(s => s.Id == dto.ServiceItemId);
        if (service is null) return BadRequest("Service not found.");

        // Vienkārša kolīzijas pārbaude: vai tieši tajā laikā jau nav pieraksts šim auto.
        var hasCollision = await db.Appointments.AnyAsync(a =>
            a.VehicleId == dto.VehicleId &&
            a.StartTime == dto.StartTime &&
            a.Status != "Canceled");

        if (hasCollision) return BadRequest("This time slot is already booked for this vehicle.");

        var entity = new Appointment
        {
            UserId = uid,
            VehicleId = dto.VehicleId,
            ServiceItemId = dto.ServiceItemId,
            StartTime = dto.StartTime,
            Status = "Booked",
            Notes = dto.Notes
        };

        db.Appointments.Add(entity);
        await db.SaveChangesAsync();
        return Ok(entity);
    }

    /// <summary>Admin piešķir mehāniķi pierakstam.</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost("{id:int}/assign")]
    public async Task<ActionResult> Assign(int id, AssignMechanicDto dto)
    {
        var appt = await db.Appointments.FindAsync(id);
        if (appt is null) return NotFound();

        var mech = await db.Users.FirstOrDefaultAsync(u => u.Id == dto.MechanicId && u.Role == "Mechanic");
        if (mech is null) return BadRequest("Mechanic not found.");

        appt.MechanicId = dto.MechanicId;
        await db.SaveChangesAsync();
        return Ok(appt);
    }

    /// <summary>Mechanic/Admin atjauno statusu.</summary>
    [Authorize(Roles = "Mechanic,Admin")]
    [HttpPost("{id:int}/status")]
    public async Task<ActionResult> UpdateStatus(int id, UpdateStatusDto dto)
    {
        var allowed = new[] { "Booked", "InProgress", "Done", "Canceled" };
        if (!allowed.Contains(dto.Status)) return BadRequest("Invalid status.");

        var appt = await db.Appointments.FindAsync(id);
        if (appt is null) return NotFound();

        // Mechanic drīkst mainīt tikai savus
        if (Role() == "Mechanic" && appt.MechanicId != CurrentUserId())
            return Forbid();

        appt.Status = dto.Status;
        await db.SaveChangesAsync();
        return Ok(appt);
    }
}
