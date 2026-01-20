using CommunityToolkit.Mvvm.ComponentModel;
using TuneHub.BL.Models.Playlist;
using TuneHub.BL.Models.PlaylistTrack;
using TuneHub.BL.Models.Track;
using TuneHub.BL.Facades;
using System.Collections.ObjectModel;
using TuneHub.BL.Facades.Interfaces;
using TuneHub.BL;
using CommunityToolkit.Mvvm.Input;
using TuneHub.DAL.Enums;
using System.Threading.Tasks;
using System.Globalization;
using System.Windows;

namespace TuneHub.App.ViewModels;

public enum PlaylistViewType
{
    NoneSelected,
    Create,
    Detail,
    Edit,
    AllSongs
}

public enum TrackViewType
{
    NoneSelected,
    Create,
    Detail,
    Edit,
    AddToPlaylist
}

public partial class MainPageViewModel(
    IPlaylistFacade playlistFacade,
    ITrackFacade trackFacade,
    IPlaylistTrackFacade playlistTrackFacade) : ViewModelBase
{
    // Facades
    private readonly IPlaylistFacade _playlistFacade = playlistFacade;
    private readonly ITrackFacade _trackFacade = trackFacade;
    private readonly IPlaylistTrackFacade _playlistTrackFacade = playlistTrackFacade;


    [ObservableProperty]
    private PlaylistViewType _currentView = PlaylistViewType.NoneSelected;
    [ObservableProperty]
    private TrackViewType _currentTrackView = TrackViewType.NoneSelected;
    [ObservableProperty]
    private IEnumerable<PlaylistListModel> _playlists = [];
    [ObservableProperty]
    private IEnumerable<TrackListModel> _allTracks = [];
    [ObservableProperty]
    private PlaylistListModel? _selectedPlaylist;
    [ObservableProperty]
    private PlaylistDetailModel? _selectedPlaylistDetail; //SelectedPlaylistDetail - PlaylistDetailModel
    [ObservableProperty]
    private PlaylistListModel? _selectedPlaylistToAddTrack;
    [ObservableProperty]
    private PlaylistTrackListModel? _selectedPlaylistTrack; //SelectedPlaylistTrack - PlaylistTrackListModel
    [ObservableProperty]
    private TrackListModel? _selectedListTrack; //SelectedListTrack - TrackListModel
    [ObservableProperty]
    private TrackDetailModel? _selectedTrackDetail; //SelectedTrackDetail

    // All songs sorting flags
    public bool sortedByTitle = false;
    public bool sortedByArtist = false;
    public bool sortedByCategory = false;
    public bool sortedByDuration = false;


    // Create new playlist Form
    [ObservableProperty]
    private string _newPlaylistName = string.Empty;
    [ObservableProperty]
    private string _newPlaylistDescription = string.Empty;
    [ObservableProperty]
    private string _newPlaylistArtUrl = string.Empty;
    [ObservableProperty]
    private PlaylistDetailModel _newPlaylist = PlaylistDetailModel.Empty;

    // Edit playlist Form
    [ObservableProperty]
    private string _editPlaylistName;
    [ObservableProperty]
    private string _editPlaylistDescription;
    [ObservableProperty]
    private string _editPlaylistArtUrl;

    // Create new track Form
    [ObservableProperty]
    private string? newTrackName = string.Empty;
    [ObservableProperty]
    private string? newTrackDescription = string.Empty;
    [ObservableProperty]
    private string? newTrackArtUrl = string.Empty;
    [ObservableProperty]
    private string? newTrackArtist = string.Empty;
    [ObservableProperty]
    private string? newTrackDuration = string.Empty;
    [ObservableProperty]
    private string? newTrackUrl = string.Empty;
    [ObservableProperty]
    private Category? _selectedCategory = null;
    public ObservableCollection<Category> AvailableCategories { get; } =
        new(Enum.GetValues(typeof(Category)).Cast<Category>());

    // Edit track Form
    [ObservableProperty]
    private string? editTrackName;
    [ObservableProperty]
    private string? editTrackDescription;
    [ObservableProperty]
    private string? editTrackArtUrl;
    [ObservableProperty]
    private string? editTrackArtist;
    [ObservableProperty]
    private string? editTrackDuration;
    [ObservableProperty]
    private Category? selectedEditTrackCategory;
    [ObservableProperty]
    private string? editTrackUrl;
    [ObservableProperty]
    private string _searchQuery = string.Empty;
    [ObservableProperty]
    private bool _isSearchEnabled;

    partial void OnSearchQueryChanged(string value)
    {
        FilterTracks();
    }
    partial void OnCurrentViewChanged(PlaylistViewType value)
    {
        IsSearchEnabled = value == PlaylistViewType.AllSongs;
    }

    private async void FilterTracks()
    {
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            AllTracks = await _trackFacade.GetAll();
            return;
        }

        var lowerQuery = SearchQuery.ToLowerInvariant();

        AllTracks = await _trackFacade.GetAsyncQuery(
            filter: query => query.Where(t =>
                t.Name.ToLower().Contains(lowerQuery) ||
                t.Artist.ToLower().Contains(lowerQuery) ||
                t.Category.ToString().ToLower().Contains(lowerQuery)
            )
        );
    }

    partial void OnSelectedPlaylistChanged(PlaylistListModel? value)
    {
        _ = LoadSelectedPlaylistDetailAsync(value);
    }
    private async Task LoadSelectedPlaylistDetailAsync(PlaylistListModel? value)
    {
        CurrentTrackView = TrackViewType.NoneSelected;
        if (value == null)
        {
            CurrentView = PlaylistViewType.NoneSelected;
            SelectedPlaylistDetail = null;
            return;
        }

        SelectedPlaylistDetail = await _playlistFacade.GetByIdAsync(value.Id);
        CurrentView = PlaylistViewType.Detail;
    }

    partial void OnSelectedPlaylistTrackChanged(PlaylistTrackListModel? value)
    {
        _ = LoadSelectedPlaylistTrackDetailAsync(value);
    }
    private async Task LoadSelectedPlaylistTrackDetailAsync(PlaylistTrackListModel? value)
    {
        if(value == null)
        {
            CurrentTrackView = TrackViewType.NoneSelected;
            SelectedTrackDetail = null;
            return;
        }

        CurrentTrackView = TrackViewType.Detail;
        SelectedTrackDetail = await _trackFacade.GetByIdAsync(value.TrackId);
    }
    partial void OnSelectedListTrackChanged(TrackListModel? value)
    {
        _ = LoadSelectedListTrackDetailAsync(value);
    }
    private async Task LoadSelectedListTrackDetailAsync(TrackListModel? value)
    {
        if (value == null)
        {
            CurrentTrackView = TrackViewType.NoneSelected;
            SelectedTrackDetail = null;
            return;
        }
        CurrentTrackView = TrackViewType.Detail;
        SelectedTrackDetail = await _trackFacade.GetByIdAsync(value.Id);
    }

    public async Task LoadPlaylistsAsync()
    {
        Playlists = await _playlistFacade.GetAll();
    }

    [RelayCommand]
    private void ShowCreateForm()
    {
        SelectedPlaylist = null;
        CurrentView = PlaylistViewType.Create;
    }

    partial void OnNewPlaylistNameChanged(string value) => CreatePlaylistCommand.NotifyCanExecuteChanged();

    public bool CanCreatePlaylist()
    {
        return !string.IsNullOrWhiteSpace(NewPlaylistName);
    }

    [RelayCommand(CanExecute = nameof(CanCreatePlaylist))]
    private async Task CreatePlaylist()
    {
        if (NewPlaylistName == null)
            return;

        NewPlaylist.Name = NewPlaylistName;
        NewPlaylist.Description = NewPlaylistDescription;
        NewPlaylist.ArtUrl = NewPlaylistArtUrl;

        SelectedPlaylistDetail = await _playlistFacade.SaveAsync(NewPlaylist);

        await LoadPlaylistsAsync();

        NewPlaylist = PlaylistDetailModel.Empty;
        NewPlaylistName = string.Empty;
        NewPlaylistDescription = string.Empty;
        NewPlaylistArtUrl = string.Empty;

        CurrentView = PlaylistViewType.Detail;
    }


    [RelayCommand]
    private void EditPlaylist()
    {
        if (SelectedPlaylistDetail is null)
            return;
        EditPlaylistName = SelectedPlaylistDetail.Name;
        EditPlaylistDescription = SelectedPlaylistDetail.Description;
        EditPlaylistArtUrl = SelectedPlaylistDetail.ArtUrl;
        CurrentView = PlaylistViewType.Edit;
    }
    partial void OnEditPlaylistNameChanged(string? value) => UpdatePlaylistCommand.NotifyCanExecuteChanged();
    public bool CanUpdatePlaylist()
    {
        return !string.IsNullOrWhiteSpace(EditPlaylistName);
    }
    [RelayCommand(CanExecute = nameof(CanUpdatePlaylist))]
    private async Task UpdatePlaylistAsync()
    {
        if (SelectedPlaylistDetail is null)
            return;


        var toSave = new PlaylistDetailModel
        {
            Id = SelectedPlaylistDetail.Id,
            Name = EditPlaylistName!,
            Description = EditPlaylistDescription,
            ArtUrl = EditPlaylistArtUrl
        };

        await _playlistFacade.SaveAsync(toSave);

        SelectedPlaylistDetail = await _playlistFacade.GetByIdAsync(toSave.Id);
        await LoadPlaylistsAsync();

        CurrentView = PlaylistViewType.Detail;
        
    }

    [RelayCommand]
    private async Task DeletePlaylistAsync()
    {
        await _playlistFacade.DeleteAsync(SelectedPlaylist.Id);
        SelectedPlaylist = null;
        SelectedPlaylistDetail = null;
        await LoadPlaylistsAsync();
        CurrentView = PlaylistViewType.NoneSelected;
    }

    [RelayCommand]
    private void AddTrack()
    {
        CurrentTrackView = TrackViewType.Create;
    }

    partial void OnNewTrackNameChanged(string value) => CreateTrackCommand.NotifyCanExecuteChanged();
    partial void OnNewTrackUrlChanged(string value) => CreateTrackCommand.NotifyCanExecuteChanged();
    partial void OnNewTrackArtistChanged(string value) => CreateTrackCommand.NotifyCanExecuteChanged();

    public bool CanCreateTrack()
    {
        return !string.IsNullOrWhiteSpace(NewTrackName)
            && !string.IsNullOrWhiteSpace(NewTrackUrl)
            && !string.IsNullOrWhiteSpace(NewTrackArtist);
    }

    [RelayCommand(CanExecute = nameof(CanCreateTrack))]
    private async Task CreateTrackAsync()
    {
        //  Create and save track
        var newTrack = TrackDetailModel.Empty;
        newTrack.Name = NewTrackName!;
        newTrack.Description = NewTrackDescription;
        newTrack.ArtUrl = NewTrackArtUrl;
        newTrack.Artist = NewTrackArtist!;
        var normalizedDuration = NewTrackDuration.Replace(',', '.');
        newTrack.Duration = double.TryParse(normalizedDuration, NumberStyles.Any,
                                    CultureInfo.InvariantCulture, out var duration)
                                    ? duration : 0;

        newTrack.Category = SelectedCategory ?? Category.Others; // Default category if none selected
        newTrack.Url = NewTrackUrl!;

        var savedTrack = await _trackFacade.SaveAsync(newTrack);

        // 4. Přepnutí zpět na detail view
        SelectedTrackDetail = savedTrack;
        CurrentTrackView = TrackViewType.Detail;
        AllTracks = await _trackFacade.GetAll();


        // 5. Reset formuláře
        NewTrackName = string.Empty;
        NewTrackDescription = string.Empty;
        NewTrackArtUrl = string.Empty;
        NewTrackArtist = string.Empty;
        NewTrackDuration = string.Empty;
        NewTrackUrl = string.Empty;
        SelectedCategory = null;


        return;
    }

    [RelayCommand]
    private async Task AllSongs()
    {
        AllTracks = await _trackFacade.GetAll();
        SelectedPlaylist = null;
        SelectedPlaylistDetail = null;
        SelectedTrackDetail = null;
        CurrentView = PlaylistViewType.AllSongs;
        CurrentTrackView = TrackViewType.NoneSelected;
    }

    [RelayCommand]
    private void EditTrack()
    {
        if (SelectedTrackDetail is null)
            return;

        EditTrackName = SelectedTrackDetail.Name;
        EditTrackDescription = SelectedTrackDetail.Description;
        EditTrackArtUrl = SelectedTrackDetail.ArtUrl;
        EditTrackArtist = SelectedTrackDetail.Artist;
        EditTrackDuration = SelectedTrackDetail.Duration.ToString(CultureInfo.InvariantCulture);
        SelectedEditTrackCategory = SelectedTrackDetail.Category;
        EditTrackUrl = SelectedTrackDetail.Url;

        CurrentTrackView = TrackViewType.Edit;
    }

    partial void OnEditTrackNameChanged(string? value) => UpdateTrackCommand.NotifyCanExecuteChanged();
    partial void OnEditTrackArtistChanged(string? value) => UpdateTrackCommand.NotifyCanExecuteChanged();
    partial void OnEditTrackUrlChanged(string? value) => UpdateTrackCommand.NotifyCanExecuteChanged();

    public bool CanUpdateTrack()
    {
        return SelectedTrackDetail is not null
            && !string.IsNullOrWhiteSpace(EditTrackName)
            && !string.IsNullOrWhiteSpace(EditTrackArtist)
            && !string.IsNullOrWhiteSpace(EditTrackUrl);
    }

    [RelayCommand(CanExecute = nameof(CanUpdateTrack))]
    private async Task UpdateTrackAsync() 
    {
        if (SelectedTrackDetail is null)
            return;

        double.TryParse(EditTrackDuration?.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var parsedDuration);


        var track = await _trackFacade.GetByIdAsync(SelectedTrackDetail.Id);
        track.Name = EditTrackName;
        track.Description = EditTrackDescription;
        track.ArtUrl = EditTrackArtUrl;
        track.Artist = EditTrackArtist!;
        track.Duration = parsedDuration;
        track.Category = SelectedEditTrackCategory ?? Category.Others; // Default category if none selected
        track.Url = EditTrackUrl!;

        await _trackFacade.SaveAsync(track);
        SelectedTrackDetail = track;
        AllTracks = await _trackFacade.GetAll();
        if(SelectedPlaylist is not null)
            LoadSelectedPlaylistDetailAsync(SelectedPlaylist);
        CurrentTrackView = TrackViewType.Detail;
    }

    [RelayCommand]
    private async Task DeleteTrackAsync()
    {
        if (SelectedTrackDetail == null)
            return;

        if(SelectedPlaylistDetail != null)
        {
            // Remove track from playlist if it exists
            await _playlistTrackFacade.DeleteTrackFromPlaylistAsync(SelectedPlaylistDetail.Id, SelectedTrackDetail.Id);
        }
        else
        {
            // Delete track from all playlists and delete the track itself
            await _playlistTrackFacade.DeleteByTrackIdAsync(SelectedTrackDetail!.Id);
            await _trackFacade.DeleteAsync(SelectedTrackDetail!.Id);
        }

        SelectedTrackDetail = null;
        AllTracks = await _trackFacade.GetAll();
        LoadSelectedPlaylistDetailAsync(SelectedPlaylist);

        CurrentTrackView = TrackViewType.NoneSelected;
    }

    [RelayCommand]
    private void AddToPlaylist()
    {
        if (SelectedTrackDetail is null)
            return;
        CurrentTrackView = TrackViewType.AddToPlaylist;

    }
    [RelayCommand]
    private async Task AddToSelectedPlaylistAsync()
    {
        if(SelectedPlaylistToAddTrack is null
            || SelectedTrackDetail is null)
            return;

        if (await _playlistTrackFacade.ExistsInPlaylistAsync(SelectedPlaylistToAddTrack.Id, SelectedTrackDetail.Id))
        {
            // Track already exists in the selected playlist
            SelectedPlaylistToAddTrack = null;
            CurrentTrackView = TrackViewType.Detail;
            return;
        }


        //SelectedPlaylistDetail.Id - id playlistu do ktereho ukladame
        var playlist = await _playlistFacade.GetByIdAsync(SelectedPlaylistToAddTrack.Id);

        // Link Track to Playlist using PlaylistTrackFacade
        var newPlaylistTrack = PlaylistTrackListModel.Empty;
        newPlaylistTrack.TrackId = SelectedTrackDetail.Id;
        newPlaylistTrack.TrackName = SelectedTrackDetail.Name;
        newPlaylistTrack.TrackArtist = SelectedTrackDetail.Artist;
        newPlaylistTrack.TrackDuration = SelectedTrackDetail.Duration;
        newPlaylistTrack.TrackCategory = SelectedTrackDetail.Category;
        newPlaylistTrack.ArtUrl = SelectedTrackDetail.ArtUrl;
        newPlaylistTrack.DateAdded = DateTime.Now;

        await _playlistTrackFacade.SaveAsync(newPlaylistTrack, SelectedPlaylistToAddTrack.Id);

        SelectedPlaylistToAddTrack = null;
        CurrentTrackView = TrackViewType.Detail;

    }

    [RelayCommand]
    private async Task OpenUrlAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
            return;
        try
        {
            Uri uri = new Uri(url);
            await Launcher.Default.OpenAsync(uri);
        }
        catch (Exception ex)
        {
        }
    }

    [RelayCommand]
    private async Task SortByTitleAsync()
    {
        AllTracks = await _trackFacade.GetSortByNameAsync(descending: sortedByTitle);

        sortedByTitle = !sortedByTitle;
        sortedByArtist = false;
        sortedByCategory = false;
        sortedByDuration = false;
    }

    [RelayCommand]
    private async Task SortByArtistAsync()
    {
        AllTracks = await _trackFacade.GetAsyncQuery(
        orderBy: sortedByArtist
            ? query => query.OrderByDescending(track => track.Artist)
            : query => query.OrderBy(track => track.Artist)
        );

        sortedByArtist = !sortedByArtist;
        sortedByTitle = false;
        sortedByCategory = false;
        sortedByDuration = false;
    }

    [RelayCommand]
    private async Task SortByCategoryAsync()
    {
        AllTracks = await _trackFacade.GetAsyncQuery(
            orderBy: query => sortedByCategory
                ? query.OrderByDescending(track => track.Category)
                : query.OrderBy(track => track.Category)
        );

        sortedByCategory = !sortedByCategory;
        sortedByTitle = false;
        sortedByArtist = false;
        sortedByDuration = false;
    }

    [RelayCommand]
    private async Task SortByDurationAsync()
    {
        AllTracks = await _trackFacade.GetAsyncQuery(
            orderBy: query => sortedByDuration
                ? query.OrderByDescending(track => track.Duration)
                : query.OrderBy(track => track.Duration)
        );

        sortedByDuration = !sortedByDuration;
        sortedByTitle = false;
        sortedByArtist = false;
        sortedByCategory = false;
}

}
