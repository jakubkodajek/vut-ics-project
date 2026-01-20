using TuneHub.BL.Facades;
using TuneHub.BL.Mappers;
using TuneHub.DAL.UnitOfWork;
using TuneHub.BL.Mappers.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using TuneHub.DAL.UnitOfWork.Implementations;
using TuneHub.DAL.UnitOfWork.Interfaces;
using TuneHub.BL.Facades.Interfaces;
using TuneHub.BL.Models.Playlist;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Mappers;

namespace TuneHub.BL;
public static class BLInstaller
{
    public static IServiceCollection AddBLServices(this IServiceCollection services)
    {
        services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();

        services.Scan(selector => selector
            .FromAssemblyOf<BusinessLogic>()
            .AddClasses(filter => filter.AssignableTo(typeof(IFacade<,,>)))
            .AsMatchingInterface()
            .WithSingletonLifetime());

        services.Scan(selector => selector
            .FromAssemblyOf<BusinessLogic>()
            .AddClasses(filter => filter.AssignableTo(typeof(IModelMapper<,,>)))
            .AsSelfWithInterfaces()
            .WithSingletonLifetime());

        return services;
    }
}
