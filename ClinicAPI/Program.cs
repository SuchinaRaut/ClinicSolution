using ClinicAPI.Data.Interfaces;
using ClinicAPI.Data.Repositories;
using ClinicAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IDoctorRepository,DoctorRepository>();
builder.Services.AddScoped<DoctorService>();

builder.Services.AddSingleton<IPatientRepository,PatientRepository>();
builder.Services.AddScoped<PatientService>();

builder.Services.AddSingleton<IAppointmentRepository,AppointmentRepository>();
builder.Services.AddScoped<AppointmentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
