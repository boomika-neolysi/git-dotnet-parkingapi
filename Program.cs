using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ParkingAPI.Data;
using ParkingAPI;

var builder = WebApplication.CreateBuilder(args);

// Add HttpContextAccessor FIRST
builder.Services.AddHttpContextAccessor();

// Add Controllers with JSON options
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.PropertyNamingPolicy = System.Text.Json.JsonNamingPolicy.CamelCase;
    });

// Add Infrastructure
builder.Services.AddInfrastructure();

// Get PathBase from configuration
var pathBase = builder.Configuration["PathBase"] ?? "";
var usePathBase = !string.IsNullOrEmpty(pathBase);

// Database Context
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
var serverVersion = ServerVersion.AutoDetect(connectionString);

builder.Services.AddDbContext<AppDbContext>((serviceProvider, options) =>
{
    options.UseMySql(connectionString, serverVersion, mysqlOptions =>
    {
        mysqlOptions.EnableRetryOnFailure(5, TimeSpan.FromSeconds(30), null);
        mysqlOptions.CommandTimeout(300);
    });
    
    if (builder.Environment.IsDevelopment())
    {
        options.EnableSensitiveDataLogging();
        options.EnableDetailedErrors();
    }
});

// JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key not configured");
var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "ParkingAPI";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "ParkingAPIClient";

if (jwtKey.Length < 64)
    throw new InvalidOperationException($"JWT Key must be at least 64 characters. Current length: {jwtKey.Length}");

var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = securityKey,
            ClockSkew = TimeSpan.Zero
        };
        
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                var authorization = context.Request.Headers["Authorization"].ToString();
                
                if (!string.IsNullOrEmpty(authorization))
                {
                    if (authorization.StartsWith("Bearer Bearer ", StringComparison.OrdinalIgnoreCase))
                        context.Token = authorization.Substring("Bearer Bearer ".Length);
                    else if (authorization.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                        context.Token = authorization.Substring("Bearer ".Length);
                }
                
                return Task.CompletedTask;
            }
        };
    });

// Authorization Policies
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole("Admin", "SuperAdmin"));
    options.AddPolicy("OperatorOnly", policy => policy.RequireRole("Operator", "Admin", "SuperAdmin"));
});

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Parking API", 
        Version = "v1",
        Description = "Parking Management System API"
    });
    
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
    });
    
    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { new OpenApiSecurityScheme { Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" } }, Array.Empty<string>() }
    });
    
    if (usePathBase)
    {
        c.AddServer(new Microsoft.OpenApi.Models.OpenApiServer { Url = pathBase });
    }
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

builder.Services.AddResponseCompression(options =>
{
    options.EnableForHttps = true;
});

var app = builder.Build();

if (usePathBase)
{
    app.UsePathBase(pathBase);
}

app.UseSwagger(c =>
{
    if (usePathBase)
    {
        c.RouteTemplate = "swagger/{documentName}/swagger.json";
        c.PreSerializeFilters.Add((swaggerDoc, httpReq) =>
        {
            swaggerDoc.Servers = new List<Microsoft.OpenApi.Models.OpenApiServer>
            {
                new Microsoft.OpenApi.Models.OpenApiServer { Url = $"{pathBase}" }
            };
        });
    }
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint(usePathBase ? $"{pathBase}/swagger/v1/swagger.json" : "/swagger/v1/swagger.json", "Parking API v1");
    c.RoutePrefix = "swagger";
});

app.UseHttpsRedirection();
app.UseResponseCompression();
app.UseCors("AllowAll");
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

// Database Initialization - ONLY MIGRATIONS, NO SEED DATA
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<AppDbContext>();
        var logger = services.GetRequiredService<ILogger<Program>>();
        
        logger.LogInformation("Applying database migrations...");
        await context.Database.MigrateAsync();
        logger.LogInformation("Migrations applied successfully");
        
        // Seed data removed - database will be empty
        logger.LogInformation("Database is ready. No seed data inserted.");
    }
    catch (Exception ex)
    {
        var logger = services.GetRequiredService<ILogger<Program>>();
        logger.LogError(ex, "An error occurred while initializing the database.");
        
        if (app.Environment.IsDevelopment())
            throw;
    }
}

app.Run();