using Microsoft.EntityFrameworkCore;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.DbAccess.Interfaces;
using StudentRegistration.Api.UseCases;
using StudentRegistration.Api.UseCases.Interfaces;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("StudentRegistration")
    ?? throw new InvalidOperationException("Connection string 'StudentRegistration' was not found.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<StudentRegistrationDbContext>(options =>
    options.UseSqlServer(connectionString));
builder.Services.AddScoped<IUserDbAccess, UserDbAccess>();
builder.Services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCase>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();
