
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using SSCafe.UserManagement.Application.Interfaces;
using SSCafe.UserManagement.Application.Services;
using SSCafe.UserManagement.Infrastructure.Repositories;
using SSCafe.UserManagement.Infrastructure.DynamoDB;
using SSCafe.UserManagement.Middleware;
using System.Text;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.Runtime;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

var builder = WebApplication.CreateBuilder(args);

// AWS DynamoDB Configuration
var awsRegion = builder.Configuration["AWS:Region"] ?? "ap-southeast-2";

builder.Services.AddSingleton<IAmazonDynamoDB>(serviceProvider =>
{
    var configuration = serviceProvider.GetRequiredService<IConfiguration>();

    var accessKey = configuration["AWS:AccessKey"];
    var secretKey = configuration["AWS:SecretKey"];

    if (!string.IsNullOrWhiteSpace(accessKey) &&
        !string.IsNullOrWhiteSpace(secretKey))
    {
        var credentials = new BasicAWSCredentials(accessKey, secretKey);

        return new AmazonDynamoDBClient(
            credentials,
            RegionEndpoint.GetBySystemName(awsRegion)
        );
    }

    return new AmazonDynamoDBClient(
        RegionEndpoint.GetBySystemName(awsRegion)
    );
});

// DynamoDB Services
builder.Services.AddSingleton<DynamoDBContext>();
builder.Services.AddSingleton<DynamoDBIdGenerator>();

// Controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Serilog
builder.Services.AddSerilog((services, configuration) =>
    configuration
        .ReadFrom.Configuration(builder.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
);

// JWT Authentication
builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme =
        JwtBearerDefaults.AuthenticationScheme;

    options.DefaultChallengeScheme =
        JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = false,
        ValidateAudience = false,
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.ASCII.GetBytes(
                builder.Configuration["Jwt:Secret"] ??
                throw new InvalidOperationException("JWT secret is missing.")
            )
        )
    };
});

// CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

// Dependency Injection
builder.Services.AddScoped<IUser, UserRepository>();
builder.Services.AddScoped<UserService>();

builder.Services.AddScoped<IRole, RoleRepository>();
builder.Services.AddScoped<RoleService>();

builder.Services.AddScoped<IUserRole, UserRoleRepository>();
builder.Services.AddScoped<UserRoleService>();

var app = builder.Build();

// Middleware
app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseSerilogRequestLogging();

app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAll");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
