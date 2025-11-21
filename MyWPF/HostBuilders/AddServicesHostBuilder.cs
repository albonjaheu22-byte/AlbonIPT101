using Domain.Commands;
using Domain.Queries;
using Framework.Commands;
using Framework.DTOs;
using Framework.Queries;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using MyWPF.Stores;
using MyWPF.ViewModels;
using MyWPF.Views;

namespace MyWPF.HostBuilders;

public static class AddServicesHostBuilder
{
    public static IHostBuilder AddServices(this IHostBuilder hostBuilder)
    {
        hostBuilder.ConfigureServices((context, services) =>
        {
            // Stores
            services.AddSingleton<ItemStore>();

            // Command Handlers
            services.AddTransient<ICommandHandler<CreateItemCommand>, CreateItemCommandHandler>();
            services.AddTransient<ICommandHandler<UpdateItemCommand>, UpdateItemCommandHandler>();
            services.AddTransient<ICommandHandler<DeleteItemCommand>, DeleteItemCommandHandler>();

            // Query Handlers
            services.AddTransient<IQueryHandler<GetAllItemsQuery, List<ItemDto>>, GetAllItemsQueryHandler>();

            // ViewModels
            services.AddTransient<MainViewModel>();

            // Views
            services.AddTransient<MainWindow>();
        });

        return hostBuilder;
    }
}
