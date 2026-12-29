namespace ImageGuessr.Api.Data;

public class User
{
    public int Id { get; init; }

    public required string Username { get; init; }

    public required string Email { get; init; }

    // DATETIME2 has no time zone; the database stores UTC.
    public DateTime CreatedAt { get; init => field = DateTime.SpecifyKind(value, DateTimeKind.Utc); }
}
