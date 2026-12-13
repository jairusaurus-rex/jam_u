using Microsoft.AspNetCore.Identity;
using StudentRegistration.Api.Models;
using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<ILoginUseCase, LoginUseCase>();
        services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
        services.AddScoped<IGetCoursesByUserIdUseCase, GetCoursesByUserIdUseCase>();
        services.AddScoped<ISetStudentCourseRequestUseCase, SetStudentCourseRequestUseCase>();
        services.AddScoped<ISetStudentCourseDropUseCase, SetStudentCourseDropUseCase>();
        services.AddScoped<IGetRequestedCoursesUseCase, GetRequestedCoursesUseCase>();
        services.AddScoped<ISetStudentCourseAdminOverrideUseCase, SetStudentCourseAdminOverrideUseCase>();
        services.AddScoped<IGetUserInfoByUserId, GetUserInfoByUserId>();
        return services;
    }
}
