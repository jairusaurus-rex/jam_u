using StudentRegistration.Api.UseCases.Interfaces;

namespace StudentRegistration.Api.UseCases;

public static class UseCaseServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCase>();
        services.AddScoped<IGetCoursesByUserIdUseCase, GetCoursesByUserIdUseCase>();
        services.AddScoped<ISetStudentCourseRequestUseCase, SetStudentCourseRequestUseCase>();
        services.AddScoped<ISetStudentCourseDropUseCase, SetStudentCourseDropUseCase>();
        services.AddScoped<IGetRequestedCoursesUseCase, GetRequestedCoursesUseCase>();
        services.AddScoped<ISetStudentCourseAdminOverrideUseCase, SetStudentCourseAdminOverrideUseCase>();
        return services;
    }
}
