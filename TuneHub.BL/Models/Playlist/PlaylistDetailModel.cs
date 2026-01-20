
using System.Collections.ObjectModel;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.DAL.Entities;

namespace TuneHub.BL.Models.Playlist;

public record PlaylistDetailModel : ModelBase
{
    private string _name;
    public string Name
    {
        get => _name;
        set
        {
            if (_name == value) return;
            _name = value;
            OnPropertyChanged();
        }
    }
    private string _description = string.Empty;
    public string Description
    {
        get => _description;
        set
        {
            if (_description == value) return;
            _description = value;
            OnPropertyChanged();
        }
    }

    private string _artUrl = string.Empty;
    public string ArtUrl
    {
        get => _artUrl;
        set
        {
            if (_artUrl == value) return;
            _artUrl = value;
            OnPropertyChanged();
        }
    }

    public ObservableCollection<PlaylistTrackListModel> Tracks { get; init; } = new();

    public static PlaylistDetailModel Empty => new()
    {
        Name = string.Empty,
        Description = string.Empty,
        ArtUrl = string.Empty,
    };
}
