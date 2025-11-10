using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Web;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using StackOverflowClone.Core.Interfaces;
using StackOverflowClone.Infrastructure.Data;
using StackOverflowClone.Infrastructure.Repositories;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Read configuration
var useMockAuth = builder.Configuration.GetValue<bool>("Development:UseMockAuth");
var enableSwagger = builder.Configuration.GetValue<bool>("Development:EnableSwagger");

// Add Database
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add Repository Pattern & Unit of Work
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IQuestionRepository, QuestionRepository>();
builder.Services.AddScoped<IAnswerRepository, AnswerRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ITagRepository, TagRepository>();
builder.Services.AddScoped<IVoteRepository, VoteRepository>();

// Add Authentication
if (useMockAuth)
{
    // Development Mode: Mock JWT Authentication
    Console.WriteLine("🔓 Running in DEVELOPMENT MODE with mock authentication");
    Console.WriteLine("⚠️  Azure AD authentication is DISABLED");

    builder.Services.AddAuthentication(options =>
    {
        options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
        options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    })
    .AddJwtBearer(options =>
    {
        var jwtSecret = builder.Configuration["Jwt:Secret"] ?? "THIS_IS_A_DEVELOPMENT_SECRET_KEY_REPLACE_IN_PRODUCTION_WITH_SECURE_KEY";
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret))
        };

        // Allow testing without auth in development
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                // Check for mock token in development
                if (context.Request.Headers.ContainsKey("X-Mock-User"))
                {
                    context.Request.Headers.TryGetValue("X-Mock-User", out var mockUser);
                    Console.WriteLine($"🔧 Mock user detected: {mockUser}");
                }
                return Task.CompletedTask;
            }
        };
    });
}
else
{
    // Production Mode: Azure AD Authentication
    Console.WriteLine("🔒 Running in PRODUCTION MODE with Azure AD authentication");

    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddMicrosoftIdentityWebApi(builder.Configuration.GetSection("AzureAd"));
}

builder.Services.AddAuthorization();

// Add CORS
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? new[] { "http://localhost:5173", "http://localhost:3000" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Add Controllers
builder.Services.AddControllers();

// Add Swagger/OpenAPI
if (enableSwagger)
{
    builder.Services.AddEndpointsApiExplorer();
    builder.Services.AddSwaggerGen(c =>
    {
        c.SwaggerDoc("v1", new OpenApiInfo
        {
            Title = "Stack Overflow Clone API",
            Version = "v1",
            Description = "A minimal Stack Overflow clone API with Azure AD authentication"
        });

        // Add JWT Authentication to Swagger
        c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
        {
            Description = "JWT Authorization header using the Bearer scheme. Example: \"Bearer {token}\"",
            Name = "Authorization",
            In = ParameterLocation.Header,
            Type = SecuritySchemeType.ApiKey,
            Scheme = "Bearer"
        });

        c.AddSecurityRequirement(new OpenApiSecurityRequirement
        {
            {
                new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference
                    {
                        Type = ReferenceType.SecurityScheme,
                        Id = "Bearer"
                    }
                },
                Array.Empty<string>()
            }
        });
    });
}

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    if (enableSwagger)
    {
        app.UseSwagger();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/swagger/v1/swagger.json", "Stack Overflow Clone API v1");
        });
    }

    // Display startup information
    Console.WriteLine("================================================");
    Console.WriteLine("Stack Overflow Clone API");
    Console.WriteLine("================================================");
    Console.WriteLine($"Environment: {app.Environment.EnvironmentName}");
    Console.WriteLine($"Mock Auth Enabled: {useMockAuth}");
    Console.WriteLine($"Swagger Enabled: {enableSwagger}");
    if (enableSwagger)
    {
        Console.WriteLine("Swagger UI: https://localhost:5001/swagger");
    }
    Console.WriteLine("================================================");
}

// Apply pending migrations and seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    try
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        context.Database.Migrate();
        Console.WriteLine("✅ Database migrations applied successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Error applying migrations: {ex.Message}");
    }
}

app.UseHttpsRedirection();

// Enable CORS
app.UseCors("AllowFrontend");

// Enable Authentication & Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
