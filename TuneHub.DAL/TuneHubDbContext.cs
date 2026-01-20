using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TuneHub.DAL.Entities;

namespace TuneHub.DAL;

public class TuneHubDbContext(DbContextOptions contextOptions, bool seedDemoData = false) : DbContext(contextOptions)
{
    public DbSet<PlaylistEntity> Playlists => Set<PlaylistEntity>();
    public DbSet<PlaylistTrackEntity> PlaylistTracks => Set<PlaylistTrackEntity>();
    public DbSet<TrackEntity> Tracks => Set<TrackEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<PlaylistEntity>()
            .HasMany(i => i.Tracks)
            .WithOne(i => i.Playlist)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TrackEntity>()
            .HasMany<PlaylistTrackEntity>()
            .WithOne(i => i.Track)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
