using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WeatherService.Data;
using WeatherService.Models;

namespace WeatherService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherController : ControllerBase
{
    private readonly AppDbContext _context;

    public WeatherController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/weather
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Weather>>> GetAll()
    {
        return await _context.Weather.ToListAsync();
    }

    // GET: api/weather/1
    [HttpGet("{id}")]
    public async Task<ActionResult<Weather>> GetById(int id)
    {
        var weather = await _context.Weather.FindAsync(id);

        if (weather == null)
        {
            return NotFound();
        }

        return weather;
    }

    // POST: api/weather
    [HttpPost]
    public async Task<ActionResult<Weather>> Create(Weather weather)
    {
        _context.Weather.Add(weather);
        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetById),
            new { id = weather.Id },
            weather);
    }

    // PUT: api/weather/1
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Weather weather)
    {
        if (id != weather.Id)
        {
            return BadRequest();
        }

        _context.Entry(weather).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Weather.Any(e => e.Id == id))
            {
                return NotFound();
            }

            throw;
        }

        return NoContent();
    }

    // DELETE: api/weather/1
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var weather = await _context.Weather.FindAsync(id);

        if (weather == null)
        {
            return NotFound();
        }

        _context.Weather.Remove(weather);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}