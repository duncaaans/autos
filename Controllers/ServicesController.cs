using AutoServiceApi.Data;
using AutoServiceApi.DTOs;
using AutoServiceApi.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AutoServiceApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ServicesController(AppDbContext db) : ControllerBase
{
    /// <summary>Atgriež pakalpojumu sarakstu.</summary>
    [HttpGet]
    public async Task<ActionResult<List<ServiceItem>>> GetAll()
        => Ok(await db.Services.AsNoTracking().ToListAsync());

    /// <summary>Pievieno jaunu pakalpojumu (tikai Admin).</summary>
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<ServiceItem>> Create(CreateServiceDto dto)
    {
        var entity = new ServiceItem
        {
            Name = dto.Name,
            DurationMinutes = dto.DurationMinutes,
            Price = dto.Price,
            Description = dto.Description
        };
        db.Services.Add(entity);
        await db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetAll), new { id = entity.Id }, entity);
    }
}
