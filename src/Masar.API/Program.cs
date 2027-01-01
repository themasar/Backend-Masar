using Masar.API;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Scalar.AspNetCore;
using Masar.Assessment.Application;
using Masar.Assessment.Infrastructure;
using Masar.Learning.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddPresentation(builder.Configuration);
builder.Services.AddAssessmentApplication();
builder.Services.AddAssessmentInfrastructure(builder.Configuration);
builder.Services.AddLearningInfrastructure(builder.Configuration);

var supabaseIssuer = builder.Configuration["Authentication:Supabase:Issuer"]!;
var supabaseAudience = builder.Configuration["Authentication:Supabase:Audience"]!;

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.Authority = supabaseIssuer;
        options.Audience = supabaseAudience;
        options.RequireHttpsMetadata = true;
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = supabaseIssuer,
            ValidateAudience = true,
            ValidAudience = supabaseAudience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidAlgorithms = [SecurityAlgorithms.EcdsaSha256],
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddCors(o => o.AddPolicy("Frontend", p => p
    .WithOrigins("http://localhost:5173", "https://masar-sage.vercel.app", "http://localhost:8443", "https://masaregy.vercel.app")
    .AllowAnyHeader()
    .AllowAnyMethod()));
builder.Services.AddAuthorization();

var app = builder.Build();

app.MapOpenApi();
app.MapScalarApiReference();
app.UseHttpsRedirection();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();