using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using TechChallengeBackEnd.Infrastructure.Data;
using TechChallengeBackEnd.Infrastructure.Repositories;
using TechChallengeBackEnd.Interfaces.Repositories;
using TechChallengeBackEnd.Interfaces.Services;
using TechChallengeBackEnd.Security;
using TechChallengeBackEnd.Services;
using TechChallengeBackEnd.Validators;

var builder = WebApplication.CreateBuilder(args);

const string FrontendCorsPolicy = "FrontendCorsPolicy";

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddAuthentication("SimpleBearer")
    .AddScheme<SimpleAuthOptions, SimpleBearerAuthenticationHandler>("SimpleBearer", _ => { });
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy => policy.RequireRole(DemoUserStore.AdminRole));
    options.AddPolicy("AddressEditors", policy => policy.RequireRole(DemoUserStore.AdminRole, DemoUserStore.UserRole));
});
builder.Services.AddCors(options =>
{
    options.AddPolicy(FrontendCorsPolicy, policy =>
    {
        policy
            .WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
                       ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

builder.Services.AddScoped<IAddressEntryRepository, AddressEntryRepository>();
builder.Services.AddScoped<IAddressEntryService, AddressEntryService>();
builder.Services.AddScoped<ICityRepository, CityRepository>();
builder.Services.AddScoped<ICityService, CityService>();
builder.Services.AddScoped<ICountryRepository, CountryRepository>();
builder.Services.AddScoped<ICountryService, CountryService>();

builder.Services.AddValidatorsFromAssemblyContaining<CreateAddressEntryRequestValidator>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsPolicy);
app.UseAuthentication();
app.UseAuthorization();
app.UseHttpsRedirection();
app.MapControllers();

app.Run();
