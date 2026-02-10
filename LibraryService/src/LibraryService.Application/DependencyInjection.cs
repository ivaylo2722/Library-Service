using FluentValidation;
using FluentValidation.AspNetCore;
using LibraryService.Application.Interfaces;
using LibraryService.Application.Mapping;
using LibraryService.Application.Services;
using Mapster;
using MapsterMapper;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryService.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        // Mapster
        var config = TypeAdapterConfig.GlobalSettings;
        MapsterConfig.Register(config);
        services.AddSingleton(config);
        services.AddScoped<IMapper, ServiceMapper>();

        // FluentValidation
        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining(typeof(DependencyInjection));

        // Application Services
        services.AddScoped<IBookService, BookService>();
        services.AddScoped<IMemberService, MemberService>();
        services.AddScoped<ILoanBusinessService, LoanBusinessService>();

        return services;
    }
}
