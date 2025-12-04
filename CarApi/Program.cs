using CarApi.Hubs;
using CarApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<CarRepository>();

builder.Services.AddSignalR();

builder.Services.AddHostedService<RegistrationCheckerService>();

var allowedOrigin = builder.Configuration["AllowedOrigin"] ?? "http://localhost:5173"; //cars-ui url
builder.Services.AddCors(options =>
{
    options.AddPolicy("LocalDev", policy =>
    {
        policy.WithOrigins(allowedOrigin)
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials(); 
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseCors("LocalDev");

app.UseAuthorization();

app.MapControllers();

app.MapHub<RegistrationHub>("/registrationHub");

app.Run();
