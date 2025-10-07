using Microsoft.AspNetCore.Mvc;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> _users = new()
    {
        new User { Id = 1, Name = "John Doe", Email = "john@example.com", Age = 30 },
        new User { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Age = 25 },
        new User { Id = 3, Name = "Bob Johnson", Email = "bob@example.com", Age = 35 }
    };

    /// <summary>
    /// Mendapatkan semua user
    /// </summary>
    /// <returns>List semua user</returns>
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAllUsers()
    {
        var users = _users.ToList();
        var countUsers = users.Count;
        return Ok(_users);
    }

    /// <summary>
    /// Mendapatkan user berdasarkan ID
    /// </summary>
    /// <param name="id">ID user</param>
    /// <returns>Data user</returns>
    [HttpGet("{id}")]
    public ActionResult<User> GetUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound($"User dengan ID {id} tidak ditemukan");
        }
        return Ok(user);
    }

    /// <summary>
    /// Mencari user berdasarkan nama
    /// </summary>
    /// <param name="name">Nama user yang dicari</param>
    /// <returns>List user yang cocok</returns>
    [HttpGet("search")]
    public ActionResult<IEnumerable<User>> SearchUsers([FromQuery] string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return BadRequest("Parameter name tidak boleh kosong");
        }

        var users = _users.Where(u => u.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
        return Ok(users);
    }

    /// <summary>
    /// Membuat user baru
    /// </summary>
    /// <param name="user">Data user yang akan dibuat</param>
    /// <returns>User yang telah dibuat</returns>
    [HttpPost]
    public ActionResult<User> CreateUser([FromBody] CreateUserRequest user)
    {
        if (user == null)
        {
            return BadRequest("Data user tidak boleh kosong");
        }

        if (string.IsNullOrEmpty(user.Name) || string.IsNullOrEmpty(user.Email))
        {
            return BadRequest("Nama dan email harus diisi");
        }

        var newUser = new User
        {
            Id = _users.Max(u => u.Id) + 1,
            Name = user.Name,
            Email = user.Email,
            Age = user.Age
        };

        _users.Add(newUser);
        return CreatedAtAction(nameof(GetUser), new { id = newUser.Id }, newUser);
    }

    /// <summary>
    /// Update user berdasarkan ID
    /// </summary>
    /// <param name="id">ID user</param>
    /// <param name="user">Data user yang akan diupdate</param>
    /// <returns>User yang telah diupdate</returns>
    [HttpPut("{id}")]
    public ActionResult<User> UpdateUser(int id, [FromBody] UpdateUserRequest user)
    {
        var existingUser = _users.FirstOrDefault(u => u.Id == id);
        if (existingUser == null)
        {
            return NotFound($"User dengan ID {id} tidak ditemukan");
        }

        if (user == null)
        {
            return BadRequest("Data user tidak boleh kosong");
        }

        existingUser.Name = user.Name ?? existingUser.Name;
        existingUser.Email = user.Email ?? existingUser.Email;
        existingUser.Age = user.Age ?? existingUser.Age;

        return Ok(existingUser);
    }

    /// <summary>
    /// Menghapus user berdasarkan ID
    /// </summary>
    /// <param name="id">ID user yang akan dihapus</param>
    /// <returns>Status penghapusan</returns>
    [HttpDelete("{id}")]
    public ActionResult DeleteUser(int id)
    {
        var user = _users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound($"User dengan ID {id} tidak ditemukan");
        }

        _users.Remove(user);
        return NoContent();
    }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class CreateUserRequest
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public int Age { get; set; }
}

public class UpdateUserRequest
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public int? Age { get; set; }
}
