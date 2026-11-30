namespace Microsoft.Extensions.DependencyInjection;

public static class OperationCoreServiceCollectionExtensions
{
    public static IServiceCollection AddCoreOperations(this IServiceCollection services)
    {
        services.AddCoreData();

        return services;
    }
}