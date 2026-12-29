using Dapper;
using Microsoft.Data.SqlClient;

namespace ImageGuessr.Api.Data;

public class UserRepository(SqlConnection connection)
{
    public async Task<IEnumerable<User>> GetAllAsync(CancellationToken ct)
    {
        const string sql = """
            SELECT [Id], [Username], [Email], [CreatedAt]
            FROM [dbo].[User]
            ORDER BY [Id]
            """;

        return await connection.QueryAsync<User>(new CommandDefinition(sql, cancellationToken: ct));
    }

    public async Task<User?> GetByIdAsync(int id, CancellationToken ct)
    {
        const string sql = """
            SELECT [Id], [Username], [Email], [CreatedAt]
            FROM [dbo].[User]
            WHERE [Id] = @id
            """;

        return await connection.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(sql, new { id }, cancellationToken: ct));
    }

    public async Task<User> CreateAsync(string username, string email, CancellationToken ct)
    {
        const string sql = """
            INSERT INTO [dbo].[User] ([Username], [Email])
            OUTPUT inserted.[Id], inserted.[Username], inserted.[Email], inserted.[CreatedAt]
            VALUES (@username, @email)
            """;

        return await connection.QuerySingleAsync<User>(
            new CommandDefinition(sql, new { username, email }, cancellationToken: ct));
    }

    /// <summary>Returns the updated user, or null if it does not exist.</summary>
    public async Task<User?> UpdateAsync(int id, string username, string email, CancellationToken ct)
    {
        const string sql = """
            UPDATE [dbo].[User]
            SET [Username] = @username, [Email] = @email
            OUTPUT inserted.[Id], inserted.[Username], inserted.[Email], inserted.[CreatedAt]
            WHERE [Id] = @id
            """;

        return await connection.QuerySingleOrDefaultAsync<User>(
            new CommandDefinition(sql, new { id, username, email }, cancellationToken: ct));
    }

    /// <summary>Returns false if the user does not exist.</summary>
    public async Task<bool> DeleteAsync(int id, CancellationToken ct)
    {
        const string sql = "DELETE FROM [dbo].[User] WHERE [Id] = @id";

        return await connection.ExecuteAsync(new CommandDefinition(sql, new { id }, cancellationToken: ct)) > 0;
    }
}
