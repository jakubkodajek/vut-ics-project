using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TuneHub.DAL.Entities;

namespace TuneHub.Common.Tests.Seeds;

public static class PlaylistSeeds
{
    public static readonly PlaylistEntity EmptyPlaylistEntity = new()
    {
        Id = default!,
        Name = default!,
        // Description is set empty
        // ArtUrl is set empty
        Tracks = new List<PlaylistTrackEntity>()
    };

    public static readonly PlaylistEntity PlaylistEntity1 = new()
    {
        Id = Guid.Parse("A1B2C3D4-E5F6-7890-1234-56789ABCDE01"),
        Name = "Chill Vibes",
        Description = "Relaxing music for chilling out",
        ArtUrl = "https://example.com/chill.jpg",
        Tracks = new List<PlaylistTrackEntity>()
    };

    public static readonly PlaylistEntity PlaylistEntity2 = new()
    {
        Id = Guid.Parse("B2C3D4E5-F678-9012-3456-789ABCDE0203"),
        Name = "Workout Energy",
        Description = "High-energy tracks for workouts",
        ArtUrl = "https://example.com/workout.jpg",
        Tracks = new List<PlaylistTrackEntity>()
    };

    public static readonly PlaylistEntity PlaylistEntityForUpdate = new()
    {
        Id = Guid.Parse("C3D4E5F6-7890-1234-5678-9ABCDE034567"),
        Name = PlaylistEntity1.Name,
        Description = PlaylistEntity1.Description,
        ArtUrl = PlaylistEntity1.ArtUrl,
        Tracks = new List<PlaylistTrackEntity>()
    };


    public static readonly PlaylistEntity PlaylistEntityForDelete = PlaylistEntity1 with
    {
        Id = Guid.Parse("D4E5F678-9012-3456-789A-BCDE04567890"),
        Tracks = new List<PlaylistTrackEntity>()
    };

    static PlaylistSeeds()
    {
        PlaylistEntity1.Tracks.Add(PlaylistTrackSeeds.PlaylistTrackEntity1);
        PlaylistEntity1.Tracks.Add(PlaylistTrackSeeds.PlaylistTrackEntity2);

        PlaylistEntityForDelete.Tracks.Add(PlaylistTrackSeeds.PlaylistTrackForDelete);
    }

    public static DbContext SeedPlaylists(this DbContext dbx)
    {
        dbx.Set<PlaylistEntity>().AddRange(
            PlaylistEntity1,
            PlaylistEntity2,
            PlaylistEntityForUpdate,
            PlaylistEntityForDelete
        );
        return dbx;
    }
}
