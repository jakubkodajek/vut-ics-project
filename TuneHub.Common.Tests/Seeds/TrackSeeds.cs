using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TuneHub.DAL.Entities;
using TuneHub.DAL.Enums;

namespace TuneHub.Common.Tests.Seeds;

public static class TrackSeeds
{
    public static readonly TrackEntity EmptyTrack = new()
    {
        Id = default!,
        Name = default!,
        // Description is set empty
        // ArtUrl is set empty
        Artist = default!,
        Duration = default!,
        Category = default!,
        Url = default!
    };

    public static readonly TrackEntity FutureBass = new()
    {
        Id = Guid.Parse("A1B2C3D4-E5F6-7890-1234-56789ABCDE01"),
        Name = "Future Bass Anthem",
        Description = "An energetic future bass track with uplifting vibes.",
        ArtUrl = "https://example.com/art1.jpg",
        Artist = "DJ Future",
        Duration = 4.2,
        Category = Category.Electronic,
        Url = "https://example.com/track1.mp3",
    };

    // Variant for update test
    public static readonly TrackEntity FutureBassUpdate = FutureBass with
    {
        Id = Guid.Parse("C3D4E5F6-7890-1234-5678-9ABCDE034567"),
        Description = "Updated description for future bass track.",
        ArtUrl = "https://example.com/art1-updated.jpg"
    };

    public static readonly TrackEntity RockLegends = new()
    {
        Id = Guid.Parse("B2C3D4E5-F678-9012-3456-789ABCDE0203"),
        Name = "Rock Legends",
        Description = "A collection of legendary rock hits.",
        ArtUrl = "https://example.com/art2.jpg",
        Artist = "The Rockers",
        Duration = 5.0,
        Category = Category.Rock,
        Url = "https://example.com/track2.mp3"
    };

    // Variant for delete test
    public static readonly TrackEntity RockLegendsDelete = RockLegends with
    {
        Id = Guid.Parse("D4E5F678-9012-3456-789A-BCDE04567890")
    };

    public static readonly TrackEntity JazzNights = new()
    {
        Id = Guid.Parse("E5F67890-1234-5678-9ABC-DE0567890123"),
        Name = "Jazz Nights",
        Description = "Smooth jazz melodies for relaxing evenings.",
        Artist = "Smooth Jazz Band",
        Duration = 3.8,
        Category = Category.Jazz,
        Url = "https://example.com/track3.mp3",
        ArtUrl = "https://example.com/art3.jpg"
    };

    public static readonly TrackEntity ClassicalSymphony = new()
    {
        Id = Guid.Parse("F6789012-3456-789A-BCDE-067890123456"),
        Name = "Classical Symphony",
        Description = "A beautiful symphony composed by the masters.",
        Artist = "Orchestra Masters",
        Duration = 7.5,
        Category = Category.Classical,
        Url = "https://example.com/track4.mp3",
        ArtUrl = "https://example.com/art4.jpg"
    };

    public static DbContext SeedTracks(this DbContext dbx)
    {
        dbx.Set<TrackEntity>().AddRange(
            FutureBass,
            RockLegends,
            FutureBassUpdate,
            RockLegendsDelete,
            JazzNights,
            ClassicalSymphony
        );
        dbx.SaveChanges();
        return dbx;
    }
}
