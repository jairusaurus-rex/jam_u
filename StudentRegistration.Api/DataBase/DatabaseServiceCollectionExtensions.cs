using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StudentRegistration.Api.Data;
using StudentRegistration.Api.DbAccess;
using StudentRegistration.Api.DbAccess.Interfaces;

namespace StudentRegistration.Api.DataBase;

public static class DatabaseServiceCollectionExtensions
{
    public static IServiceCollection AddDatabaseServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("StudentRegistration")
            ?? throw new InvalidOperationException(
                "Connection string 'StudentRegistration' was not found.");

        services.AddDbContext<StudentRegistrationDbContext>(
            options => options.UseSqlServer(connectionString));
        services.AddScoped<IUserDbAccess, UserDbAccess>();
        services.AddScoped<ICourseDbAccess, CourseDbAccess>();
        services.AddScoped<IStudentCourseDbAccess, StudentCourseDbAccess>();
        services.AddScoped<ICourseOfferingDbAccess, CourseOfferingDbAccess>();
        
        
        return services;
    }
}
