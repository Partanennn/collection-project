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
  .Services.AddIdentityApiEndpoints<User>(options =>
  {
    options.User.RequireUniqueEmail = true;
    options.Password.RequiredLength = 10;
  })
  .AddRoles<IdentityRole<int>>()
  .AddEntityFrameworkStores<AppDbContext>();
builder.Services.AddAuthorization();

builder.Services.AddCors(options =>
  options.AddPolicy("frontend", policy =>
    policy.WithOrigins(cfg["CLIENT_ORIGIN"] ?? "").AllowAnyHeader().AllowAnyMethod()
  )
);

// Services
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<IUserService, UserService>();

var app = builder.Build();

app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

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

app.MapGroup("/api/auth").WithTags("Auth").MapIdentityApi<User>();

app.MapControllers().RequireAuthorization();

app.UseHttpsRedirection();

app.Run();
