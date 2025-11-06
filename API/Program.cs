using API.Core;
using Microsoft.AspNetCore.Mvc;
using Scalar.AspNetCore;
using System.Text.Json.Serialization.Metadata;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddOpenApi();

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, new DefaultJsonTypeInfoResolver());
});

builder.Services.AddSingleton<IClock>(_ => new SystemClock());
builder.Services.AddSingleton<IUserRepository, InMemoryUserRepository>();
builder.Services.AddSingleton<IEmailSender, ConsoleEmailSender>();

builder.Services.AddScoped<UserService>();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();

app.MapGet("/users/{id:int}", async (int id, UserService service, CancellationToken ct) =>
{
    var dto = await service.GetAsync(id, ct);

    return dto is null ? Results.NotFound() : Results.Ok(dto);
});

app.MapPost("/users", async ([FromBody] RegisterUserRequest req, UserService service, CancellationToken ct) =>
{
    var dto = await service.RegisterAsync(req, ct);

    return Results.Created($"/users/{dto.Id}", dto);
});

app.Run();

public class SystemClock : IClock
{
    public DateTime Now => DateTime.UtcNow;
}

public class InMemoryUserRepository : IUserRepository
{
    private readonly Dictionary<int, User> _db = new();
    private int _id = 1;

    public Task<User?> GetByIdAsync(int id, CancellationToken ct = default)
        => Task.FromResult(_db.TryGetValue(id, out var u) ? u : null);

    public Task<User> CreateAsync(string email, string name, CancellationToken ct = default)
    {
        var u = new User(_id++, email, name);
        _db[u.Id] = u;

        return Task.FromResult(u);
    }
}

public class ConsoleEmailSender : IEmailSender
{
    public Task SendWelcomeEmailAsync(User user, CancellationToken ct = default)
    {
        Console.WriteLine($"[Email] Hello World, {user.Email}");

        return Task.CompletedTask;
    }
}