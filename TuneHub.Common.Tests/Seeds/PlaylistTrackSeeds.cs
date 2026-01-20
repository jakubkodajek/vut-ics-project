using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TuneHub.DAL.Entities;

namespace TuneHub.Common.Tests.Seeds;

public static class PlaylistTrackSeeds
{
    public static readonly PlaylistTrackEntity EmptyPlaylistTrackEntity = new()
    {
        Id = default!,
        PlaylistId = default,
        TrackId = default,
        DateAdded = default,
        Playlist = null!,
        Track = null!
    };

    public static readonly PlaylistTrackEntity PlaylistTrackEntity1 = new()
    {
        Id = Guid.Parse("11111111-2222-3333-4444-555555555555"),
        PlaylistId = PlaylistSeeds.PlaylistEntity1.Id,
        TrackId = TrackSeeds.FutureBass.Id,
        DateAdded = DateTime.UtcNow,
        Playlist = null!,
        Track = null!
    };

    public static readonly PlaylistTrackEntity PlaylistTrackEntity2 = new()
    {
        Id = Guid.Parse("66666666-7777-8888-9999-000000000000"),
        PlaylistId = PlaylistSeeds.PlaylistEntity1.Id,
        TrackId = TrackSeeds.RockLegends.Id,
        DateAdded = DateTime.UtcNow,
        Playlist = null!,
        Track = null!
    };

    // Variant for update test
    public static readonly PlaylistTrackEntity PlaylistTrackForUpdate = new()
    {
        Id = Guid.Parse("AABBCCDD-EEFF-1122-3344-556677889900"),
        PlaylistId = PlaylistSeeds.PlaylistEntity1.Id,
        TrackId = TrackSeeds.JazzNights.Id,
        DateAdded = DateTime.UtcNow.AddDays(-2),
        Playlist = null!,
        Track = null!
    };
    // Variant for delete test
    public static readonly PlaylistTrackEntity PlaylistTrackForDelete = new()
    {
        Id = Guid.Parse("99999999-AAAA-BBBB-CCCC-DDDDDDDDDDDD"),
        PlaylistId = PlaylistSeeds.PlaylistEntityForDelete.Id,
        TrackId = TrackSeeds.ClassicalSymphony.Id,
        DateAdded = DateTime.UtcNow.AddMonths(-1),
        Playlist = null!,
        Track = null!
    };

    public static DbContext SeedPlaylistTracks(this DbContext dbx)
    {
        dbx.Set<PlaylistTrackEntity>().AddRange(
            PlaylistTrackEntity1,
            PlaylistTrackEntity2,
            PlaylistTrackForUpdate,
            PlaylistTrackForDelete
        );
        dbx.SaveChanges();
        return dbx;
    }
}
