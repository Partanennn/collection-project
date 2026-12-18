using System.Text.Json.Serialization;
using Collection.Api.Features.Books;
using Collection.Api.Features.Movies;
using Collection.Api.Features.Users;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using Scalar.AspNetCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

string connectionString;
if (!string.IsNullOrWhiteSpace(cfg["DB_NAME"]))
{
  connectionString = new NpgsqlConnectionStringBuilder
  {
    Host = cfg["DB_HOST"],
    Port = int.Parse(cfg["DB_PORT"] ?? "5432"),
    Database = cfg["DB_NAME"],
    Username = cfg["DB_USER"],
    Password = cfg["DB_PASSWORD"],
  }.ConnectionString;
}
else
{
  connectionString = cfg.GetConnectionString("Default")
    ?? throw new InvalidOperationException("No database configuration found");
}

builder
  .Services.AddControllers()
  .AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())
  );
builder.Services.AddOpenApi();
builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(connectionString)
);

// Identity
builder
  .Services.AddIdentityCore<User>()
  .AddRoles<IdentityRole<int>>()
  .AddEntityFrameworkStores<AppDbContext>();

// Services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
  var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  await dbContext.Database.MigrateAsync();

  if (app.Environment.IsDevelopment())
  {
    await DevelopmentDataSeeder.SeedDevelopmentDataAsync(dbContext);
  }
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
  app.MapOpenApi();
  app.MapScalarApiReference();
}

app.MapControllers();

app.UseHttpsRedirection();

app.Run();
