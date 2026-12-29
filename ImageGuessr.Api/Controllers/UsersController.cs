using ImageGuessr.Api.Data;
using ImageGuessr.Api.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace ImageGuessr.Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UsersController(UserRepository users) : ControllerBase
{
    [HttpGet]
    public async Task<IEnumerable<User>> GetAll(CancellationToken ct)
    {
        return await users.GetAllAsync(ct);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetById(int id, CancellationToken ct)
    {
        var user = await users.GetByIdAsync(id, ct);
        return user is null ? NotFound() : user;
    }

    [HttpPost]
    [ProducesResponseType<User>(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> Create(UserRequest request, CancellationToken ct)
    {
        try
        {
            var user = await users.CreateAsync(request.Username, request.Email, ct);
            return CreatedAtAction(nameof(GetById), new { id = user.Id }, user);
        }
        catch (SqlException e) when (IsDuplicate(e))
        {
            return DuplicateUser();
        }
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType<User>(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<User>> Update(int id, UserRequest request, CancellationToken ct)
    {
        try
        {
            var user = await users.UpdateAsync(id, request.Username, request.Email, ct);
            return user is null ? NotFound() : user;
        }
        catch (SqlException e) when (IsDuplicate(e))
        {
            return DuplicateUser();
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        return await users.DeleteAsync(id, ct) ? NoContent() : NotFound();
    }

    // SQL Server's unique index and unique constraint violations.
    private static bool IsDuplicate(SqlException e) => e.Number is 2601 or 2627;

    private ObjectResult DuplicateUser() =>
        Problem(statusCode: StatusCodes.Status409Conflict, detail: "Username or email is already taken.");
}
