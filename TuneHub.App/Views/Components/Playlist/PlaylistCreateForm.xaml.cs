namespace TuneHub.App.Views.Components.Playlist;

public partial class PlaylistCreateForm : ContentView
{
    public PlaylistCreateForm()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty NewPlaylistNameProperty =
        BindableProperty.Create(nameof(NewPlaylistName), typeof(string), typeof(PlaylistCreateForm), string.Empty);

    public string NewPlaylistName
    {
        get => (string)GetValue(NewPlaylistNameProperty);
        set => SetValue(NewPlaylistNameProperty, value);
    }

    public static readonly BindableProperty NewPlaylistDescriptionProperty =
        BindableProperty.Create(nameof(NewPlaylistDescription), typeof(string), typeof(PlaylistCreateForm), string.Empty);

    public string NewPlaylistDescription
    {
        get => (string)GetValue(NewPlaylistDescriptionProperty);
        set => SetValue(NewPlaylistDescriptionProperty, value);
    }

    public static readonly BindableProperty NewPlaylistArtUrlProperty =
        BindableProperty.Create(nameof(NewPlaylistArtUrl), typeof(string), typeof(PlaylistCreateForm), string.Empty);

    public string NewPlaylistArtUrl
    {
        get => (string)GetValue(NewPlaylistArtUrlProperty);
        set => SetValue(NewPlaylistArtUrlProperty, value);
    }

    public static readonly BindableProperty CreatePlaylistCommandProperty =
        BindableProperty.Create(nameof(CreatePlaylistCommand), typeof(Command), typeof(PlaylistCreateForm));

    public Command CreatePlaylistCommand
    {
        get => (Command)GetValue(CreatePlaylistCommandProperty);
        set => SetValue(CreatePlaylistCommandProperty, value);
    }
}
