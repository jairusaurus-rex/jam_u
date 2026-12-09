using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.Persistence;
using StudentRegistration.Api.UseCases;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("StudentRegistration")
    ?? throw new InvalidOperationException("Connection string 'StudentRegistration' was not found.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StudentRegistrationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IStudentRepository, StudentRepository>();
builder.Services.AddScoped<RegisterStudentUseCase>();
builder.Services.AddScoped<GetStudentUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
