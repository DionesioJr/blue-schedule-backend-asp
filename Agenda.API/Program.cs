using System.Text;
using Agenda.Application.Mappings;
using Agenda.Application.Services;
using Agenda.Domain.Interfaces;
using Agenda.Infrastructure.Data;
using Agenda.Infrastructure.Repositories;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.AspNetCore.Server.Kestrel.Core;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Configure routing to use lowercase URLs
builder.Services.Configure<RouteOptions>(options =>
{
    options.LowercaseUrls = true;
    options.LowercaseQueryStrings = false;
});

// Entity Framework Configuration
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        ServerVersion.AutoDetect(builder.Configuration.GetConnectionString("DefaultConnection"))
    ));

// JWT Authentication Configuration
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["JwtSettings:Issuer"],
            ValidAudience = builder.Configuration["JwtSettings:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(builder.Configuration["JwtSettings:SecretKey"]!)),
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

// CORS Configuration
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// AutoMapper Configuration
builder.Services.AddAutoMapper(assemblies: typeof(AutoMapperProfile).Assembly);

// FluentValidation Configuration
builder.Services.AddFluentValidationAutoValidation()
    .AddFluentValidationClientsideAdapters();
builder.Services.AddValidatorsFromAssemblyContaining<Program>();

// Repository Registration
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IContactRepository, ContactRepository>();

// Service Registration
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<IContactService, ContactService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Swagger Configuration
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { 
        Title = "Blue Schedule API", 
        Version = "v1",
        Description = "API para gerenciamento de agenda de contatos"
    });
    
    // JWT Authentication para Swagger
    c.AddSecurityDefinition("Bearer", new()
    {
        Name = "Authorization",
        Type = Microsoft.OpenApi.Models.SecuritySchemeType.ApiKey,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = Microsoft.OpenApi.Models.ParameterLocation.Header,
        Description = "Insira 'Bearer' seguido do seu JWT token"
    });
    
    c.AddSecurityRequirement(new()
    {
        {
            new()
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            new string[] {}
        }
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Blue Schedule API v1");
        c.RoutePrefix = "swagger";
    });
    app.MapOpenApi();
}

// Log das URLs no startup
app.Lifetime.ApplicationStarted.Register(() =>
{
    var addresses = app.Services.GetService<IServer>()?.Features?.Get<IServerAddressesFeature>()?.Addresses;
    if (addresses != null)
    {
        var logger = app.Services.GetRequiredService<ILogger<Program>>();
        foreach (var address in addresses)
        {
            logger.LogInformation("🌐 API disponível em: {Address}", address);
            logger.LogInformation("📖 Swagger disponível em: {Address}/swagger", address);
        }
    }
});

// HTTPS Redirection apenas se HTTPS estiver configurado
if (app.Environment.IsDevelopment())
{
    // Em desenvolvimento, não force HTTPS redirection se só HTTP estiver configurado
    var serverAddresses = app.Services.GetService<IServer>()?.Features?.Get<IServerAddressesFeature>()?.Addresses;
    if (serverAddresses?.Any(a => a.StartsWith("https")) == true)
    {
        app.UseHttpsRedirection();
    }
}
else
{
    app.UseHttpsRedirection();
}

// Use CORS
app.UseCors("AllowAll");

// Use Authentication and Authorization
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Endpoint para gerar PDF do Swagger
app.MapGet("/swagger/pdf", async (HttpContext context) =>
{
    var swaggerUrl = $"{context.Request.Scheme}://{context.Request.Host}/swagger";
    var html = $@"
    <!DOCTYPE html>
    <html>
    <head>
        <title>Blue Schedule API Documentation</title>
        <style>
            body {{ font-family: Arial, sans-serif; margin: 20px; }}
            h1 {{ color: #1976d2; }}
        </style>
    </head>
    <body>
        <h1>Blue Schedule API Documentation</h1>
        <p><strong>Generated:</strong> {DateTime.Now:yyyy-MM-dd HH:mm:ss}</p>
        <p><strong>Version:</strong> 1.0</p>
        <p><strong>Environment:</strong> {app.Environment.EnvironmentName}</p>
        <p><strong>Swagger URL:</strong> <a href='{swaggerUrl}'>{swaggerUrl}</a></p>
        <hr>
        <iframe src='{swaggerUrl}' width='100%' height='800px' style='border: 1px solid #ccc;'></iframe>
    </body>
    </html>";
    
    context.Response.ContentType = "text/html";
    await context.Response.WriteAsync(html);
}).WithOpenApi(operation => new(operation)
{
    Summary = "Gerar PDF do Swagger",
    Description = "Página para imprimir/salvar Swagger como PDF"
});

// Endpoint raiz para testar no browser
app.MapGet("/", () => new
{
    Message = "🚀 Blue Schedule API está funcionando!",
    Version = "1.0",
    Environment = app.Environment.EnvironmentName,
    Endpoints = new
    {
        Swagger = "/swagger",
        OpenAPI = "/openapi/v1.json",
        Auth = "/api/auth",
        Users = "/api/users",
        Contacts = "/api/contacts"
    },
    Status = "✅ Online"
}).WithOpenApi(operation => new(operation)
{
    Summary = "Status da API",
    Description = "Endpoint para verificar se a API está funcionando"
});

app.Run();
