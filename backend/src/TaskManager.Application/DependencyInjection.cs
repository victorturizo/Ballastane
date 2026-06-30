using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Application.Auth.Services;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.Tasks.Services;

namespace TaskManager.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IAuthService, AuthService>();

        // Registers every AbstractValidator<T> in this assembly.
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly, ServiceLifetime.Scoped);

        return services;
    }
}
