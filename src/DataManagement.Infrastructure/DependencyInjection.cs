using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using DataManagement.Core.Interfaces;
using DataManagement.Infrastructure.Data;
using DataManagement.Infrastructure.Repositories;

namespace DataManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        // Add Entity Framework
        services.AddDbContext<DataManagementDbContext>(options =>
            options.UseSqlServer(connectionString));

        // Add repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IReceiptRepository, ReceiptRepository>();
        services.AddScoped<IStoreRepository, StoreRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Add generic repository
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        return services;
    }
}