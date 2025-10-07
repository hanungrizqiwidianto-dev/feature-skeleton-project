using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class WeatherForecastController : ControllerBase
{
    private static readonly string[] Summaries = new[]
    {
        "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
    };

    private readonly ILogger<WeatherForecastController> _logger;

    public WeatherForecastController(ILogger<WeatherForecastController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Mendapatkan data cuaca untuk 5 hari ke depan
    /// </summary>
    /// <returns>List data cuaca</returns>
    [HttpGet]
    public IEnumerable<WeatherForecast> Get()
    {
        return Enumerable.Range(1, 5).Select(index => new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            Summaries[Random.Shared.Next(Summaries.Length)]
        ))
        .ToArray();
    }

    /// <summary>
    /// Mendapatkan data cuaca berdasarkan ID
    /// </summary>
    /// <param name="id">ID cuaca</param>
    /// <returns>Data cuaca</returns>
    [HttpGet("{id}")]
    public ActionResult<WeatherForecast> GetById(int id)
    {
        if (id <= 0)
        {
            return BadRequest("ID harus lebih dari 0");
        }

        var weather = new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now.AddDays(id)),
            Random.Shared.Next(-20, 55),
            Summaries[Random.Shared.Next(Summaries.Length)]
        );

        return Ok(weather);
    }

    /// <summary>
    /// Membuat data cuaca baru
    /// </summary>
    /// <param name="weather">Data cuaca yang akan dibuat</param>
    /// <returns>Data cuaca yang telah dibuat</returns>
    [HttpPost]
    public ActionResult<WeatherForecast> Create([FromBody] WeatherForecast weather)
    {
        if (weather == null)
        {
            return BadRequest("Data cuaca tidak boleh kosong");
        }

        // Simulasi menyimpan data - buat instance baru dengan tanggal sekarang
        weather = new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now),
            weather.TemperatureC,
            weather.Summary
        );
        
        return CreatedAtAction(nameof(GetById), new { id = 1 }, weather);
    }

    /// <summary>
    /// Update data cuaca berdasarkan ID
    /// </summary>
    /// <param name="id">ID cuaca</param>
    /// <param name="weather">Data cuaca yang akan diupdate</param>
    /// <returns>Data cuaca yang telah diupdate</returns>
    [HttpPut("{id}")]
    public ActionResult<WeatherForecast> Update(int id, [FromBody] WeatherForecast weather)
    {
        if (id <= 0)
        {
            return BadRequest("ID harus lebih dari 0");
        }

        if (weather == null)
        {
            return BadRequest("Data cuaca tidak boleh kosong");
        }

        // Simulasi update data - buat instance baru dengan tanggal sekarang
        weather = new WeatherForecast(
            DateOnly.FromDateTime(DateTime.Now),
            weather.TemperatureC,
            weather.Summary
        );
        
        return Ok(weather);
    }

    /// <summary>
    /// Menghapus data cuaca berdasarkan ID
    /// </summary>
    /// <param name="id">ID cuaca yang akan dihapus</param>
    /// <returns>Status penghapusan</returns>
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        if (id <= 0)
        {
            return BadRequest("ID harus lebih dari 0");
        }

        // Simulasi penghapusan data
        return NoContent();
    }
}

public record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
