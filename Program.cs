using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDb>(o => o.UseNpgsql("Host=127.0.0.1;Database=accounts;Username=user;Password=user"));

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDb>().Database.EnsureCreated();
}

app.UseDefaultFiles();
app.UseStaticFiles();

var hasher=new PasswordHasher<User>();

app.MapPost("/api/login/", async (Credentials c, AppDb db) =>
{
    var user=await db.Users.FirstOrDefaultAsync(u => u.Username == c.Username);
    if(user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, c.Password) == PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    return Results.Ok();
});

app.MapPost("/api/register",async (Credentials c, AppDb db) =>
{
    if(string.IsNullOrWhiteSpace(c.Username) || string.IsNullOrWhiteSpace(c.Password))
        return Results.BadRequest("Please enter an username and a password.");
    if(await db.Users.AnyAsync(u => u.Username == c.Username))
        return Results.Conflict("Username already taken.");
    var user = new User{Username=c.Username};
    user.PasswordHash=hasher.HashPassword(user, c.Password);
    db.Users.Add(user);
    try{ await db.SaveChangesAsync();}
    catch(DbUpdateException){return Results.Conflict("Username already taken.");}
    return Results.Ok();
});

app.MapPost("/api/delete", async (Credentials c, AppDb db) =>
{
    var user=await db.Users.FirstOrDefaultAsync(u => u.Username == c.Username);
    if(user is null || hasher.VerifyHashedPassword(user, user.PasswordHash, c.Password)==PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    db.Users.Remove(user);
    await db.SaveChangesAsync();
    return Results.Ok();
});

app.Run();

record Credentials(string Username, string Password);

class User
{
    public int Id {get; set;}
    public string Username {get; set;} = "";
    public string PasswordHash {get; set;} = "";
}

class AppDb : DbContext
{
    public AppDb(DbContextOptions<AppDb> options) : base(options){}
    public DbSet<User> Users => Set<User>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
    }
}