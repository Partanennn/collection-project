using System.Text.Json.Serialization;
using Collection.Api.Features.Books;
using Collection.Api.Features.Movies;
using Collection.Api.Features.Users;
using DotNetEnv;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi;
using Npgsql;
using Scalar.AspNetCore;

Env.TraversePath().Load();

var builder = WebApplication.CreateBuilder(args);
var cfg = builder.Configuration;

// Database connection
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
builder.Services.AddDbContext<AppDbContext>(options =>
  options.UseNpgsql(connectionString)
);

builder
  .Services.AddControllers()
  .AddJsonOptions(o =>
    o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter())
  );

// OpenApi/Scalar config
builder.Services.AddOpenApi(options =>
{
  options.AddDocumentTransformer(
    (document, context, cancellationToken) =>
    {
      document.Components ??= new OpenApiComponents();
      document.Components.SecuritySchemes ??=
        new Dictionary<string, IOpenApiSecurityScheme>();
      document.Components.SecuritySchemes["Bearer"] = new OpenApiSecurityScheme
      {
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        Description = "Paste the accessToken from /api/auth/login",
      };

      // applies the scheme to every operation in the document
      document.Security =
      [
        new OpenApiSecurityRequirement
        {
          [new OpenApiSecuritySchemeReference("Bearer", document)] = [],
        },
      ];

      return Task.CompletedTask;
    }
  );
});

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

// Security
app.UseCors("frontend");
app.UseAuthentication();
app.UseAuthorization();

// Seeding, Admin role creation
using (var scope = app.Services.CreateScope())
{
  var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
  await dbContext.Database.MigrateAsync();

  if (app.Environment.IsDevelopment())
  {
    await DevelopmentDataSeeder.SeedDevelopmentDataAsync(dbContext);
  }

  // Seed roles and first admin

  var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<int>>>();
  var users = scope.ServiceProvider.GetRequiredService<UserManager<User>>();

  if (!await roles.RoleExistsAsync(Roles.Admin))
    await roles.CreateAsync(new IdentityRole<int>(Roles.Admin));

  var email = cfg["ADMIN_EMAIL"];
  var password = cfg["ADMIN_PASSWORD"];
  var admins = await users.GetUsersInRoleAsync(Roles.Admin);
  if (
    admins.Count == 0
    && !string.IsNullOrWhiteSpace(email)
    && !string.IsNullOrWhiteSpace(password)
    && await users.FindByEmailAsync(email) is null
  )
  {
    var admin = new User
    {
      UserName = email,
      Email = email,
      Name = "Admin",
      EmailConfirmed = true,
    };
    var result = await users.CreateAsync(admin, password);
    if (result.Succeeded)
      await users.AddToRoleAsync(admin, "Admin");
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
