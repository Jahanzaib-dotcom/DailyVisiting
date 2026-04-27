using DailyVisitorAPI.Repositories;
using DailyVisitorAPI.Data;
using DailyVisitorAPI.Services;
using Microsoft.OpenApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// =========================
// ADD CONTROLLERS
// =========================
builder.Services.AddControllers();

// =========================
// SWAGGER
// =========================
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter: Bearer YOUR_TOKEN"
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
            new string[] {}
        }
    });
});

// =========================
// DATABASE
// =========================
builder.Services.AddSingleton<SqlConnectionFactory>();

// =========================
// REPOSITORIES
// =========================
builder.Services.AddScoped<UserRepository>();
builder.Services.AddScoped<AddressRepository>();
builder.Services.AddScoped<ServiceProviderRepository>();
builder.Services.AddScoped<ServiceRepository>();
builder.Services.AddScoped<ShiftRepository>();
builder.Services.AddScoped<ProvideServiceWithShiftRepository>();
builder.Services.AddScoped<ResidentRequestProviderServiceRepository>();
builder.Services.AddScoped<RequestMessageRepository>();
builder.Services.AddScoped<SubscriptionRepository>();
builder.Services.AddScoped<AttendanceRepository>();
builder.Services.AddScoped<ResidentActivityRepository>();
builder.Services.AddScoped<ProviderScheduleRepository>();
builder.Services.AddScoped<ProviderServicesRepository>();
builder.WebHost.UseUrls("http://0.0.0.0:5042");
// =========================
// JWT SERVICE
// =========================
builder.Services.AddScoped<JwtService>();

// =========================
// JWT AUTHENTICATION
// =========================
var key = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(key))
{
    throw new InvalidOperationException("JWT key is not configured (Jwt:Key).");
}

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidateLifetime = true,
        ValidateIssuerSigningKey = true,

        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"],
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
    };
});

var app = builder.Build();

// =========================
// SWAGGER
// =========================
app.UseSwagger();
app.UseSwaggerUI();

// =========================
// MIDDLEWARE
// =========================
//app.UseHttpsRedirection();

// 🔥 VERY IMPORTANT (NEW)
app.UseAuthentication();

app.UseAuthorization();

// =========================
// MAP CONTROLLERS
// =========================
app.MapControllers();

app.Run();