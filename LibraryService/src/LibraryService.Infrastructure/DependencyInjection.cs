using LibraryService.Domain.Interfaces;
using LibraryService.Infrastructure.Mongo;
using LibraryService.Infrastructure.Options;
using LibraryService.Infrastructure.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryService.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoSettings>(configuration.GetSection(MongoSettings.SectionName));

        // IOptionsMonitor usage lives inside MongoContext
        services.AddSingleton<MongoContext>();
        services.AddSingleton<DbInitializer>();

        // Repositories
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<IMemberRepository, MemberRepository>();
        services.AddScoped<ILoanRecordRepository, LoanRecordRepository>();

        return services;
    }
}
