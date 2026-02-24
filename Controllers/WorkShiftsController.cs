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
public class WorkShiftsController(AppDbContext db) : ControllerBase
{
    private int CurrentUserId() => int.Parse(User.FindFirstValue("userId")!);

    /// <summary>Mehāniķis redz savas maiņas; Admin redz visas.</summary>
    [Authorize(Roles = "Mechanic,Admin")]
    [HttpGet]
    public async Task<ActionResult<List<WorkShift>>> Get()
    {
        var role = User.FindFirstValue(ClaimTypes.Role);
        var uid = CurrentUserId();

        var q = db.WorkShifts
            .Include(ws => ws.Mechanic)
            .AsNoTracking()
            .AsQueryable();
        if (role == "Mechanic") q = q.Where(ws => ws.MechanicId == uid);

        return Ok(await q.ToListAsync());
    }

    /// <summary>Izveido maiņu (Mechanic sev vai Admin jebkuram – vienkāršoti: sev).</summary>
    [Authorize(Roles = "Mechanic,Admin")]
    [HttpPost]
    public async Task<ActionResult<WorkShift>> Create(CreateWorkShiftDto dto)
    {
        var uid = CurrentUserId();
        if (dto.EndTime <= dto.StartTime) return BadRequest("EndTime must be after StartTime.");

        var entity = new WorkShift
        {
            MechanicId = uid,
            StartTime = dto.StartTime,
            EndTime = dto.EndTime
        };

        db.WorkShifts.Add(entity);
        await db.SaveChangesAsync();
        return Ok(entity);
    }
}
