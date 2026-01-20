using System;
using System.Collections.Generic;
using System.Linq;
using TuneHub.DAL.Factories;
using TuneHub.DAL.Mappers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;


namespace TuneHub.DAL;
public static class DALInstaller
{
    public static IServiceCollection AddDALServices(this IServiceCollection services)
    {
        services.AddSingleton<IDbContextFactory<TuneHubDbContext>>(
            new DbContextSqlLiteFactory("tunehub.db")
        );

        services.AddSingleton<PlaylistEntityMapper>();
        services.AddSingleton<PlaylistTrackEntityMapper>();
        services.AddSingleton<TrackEntityMapper>();

        return services;
    }
}
