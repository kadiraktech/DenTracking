using DenTracking.Business.Contracts;
using DenTracking.Business.Options;
using DenTracking.Business.Services;
using Microsoft.Extensions.DependencyInjection;

namespace DenTracking.Business.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        services.AddOptions<SmtpSettings>()
            .BindConfiguration("Smtp");

        services.AddScoped<ICryptoService, CryptoService>();
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IGoalService, GoalService>();
        services.AddScoped<IEntryService, EntryService>();
        services.AddScoped<INoteService, NoteService>();
        services.AddScoped<IRecommendationService, RecommendationService>();

        return services;
    }
}
