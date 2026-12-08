using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connString="Host=127.0.0.1;Database=accounts;Username=user;Password=user";

await using var db=NpgsqlDataSource.Create(connString);

await using (var cmd=db.CreateCommand(
    "CREATE TABLE IF NOT EXISTS users (id SERIAL PRIMARY KEY, username TEXT NOT NULL UNIQUE, password TEXT NOT NULL)"
))
{
    await cmd.ExecuteNonQueryAsync();
}

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapPost("/api/login", async (User user) =>
{
    if(string.IsNullOrWhiteSpace(user.Username) || string.IsNullOrWhiteSpace(user.Password))
        return Results.BadRequest("Username and password pls");
    await using var cmd = db.CreateCommand(
        "INSERT INTO users (username, password) VALUES (@username, @password) ON CONFLICT (username) DO NOTHING"
    );
    cmd.Parameters.AddWithValue("username",user.Username);
    cmd.Parameters.AddWithValue("password",user.Password);
    int added = await cmd.ExecuteNonQueryAsync();
    return added == 1 ? Results.Ok() : Results.Conflict("Username already taken L bozo");
});

app.Run();

record User(string Username, string Password);