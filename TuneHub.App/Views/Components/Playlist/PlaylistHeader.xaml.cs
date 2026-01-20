namespace TuneHub.App.Views.Components.Playlist;

public partial class PlaylistHeader : ContentView
{
    public PlaylistHeader()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty UserAvatarProperty =
        BindableProperty.Create(nameof(UserAvatar), typeof(string), typeof(PlaylistHeader), default(string));

    public string UserAvatar
    {
        get => (string)GetValue(UserAvatarProperty);
        set => SetValue(UserAvatarProperty, value);
    }

    public static readonly BindableProperty SearchTextProperty =
        BindableProperty.Create(nameof(SearchText), typeof(string), typeof(PlaylistHeader), string.Empty, BindingMode.TwoWay);

    public string SearchText
    {
        get => (string)GetValue(SearchTextProperty);
        set => SetValue(SearchTextProperty, value);
    }

    public static readonly BindableProperty IsSearchEnabledProperty =
    BindableProperty.Create(
        nameof(IsSearchEnabled),
        typeof(bool),
        typeof(PlaylistHeader),
        true);

    public bool IsSearchEnabled
    {
        get => (bool)GetValue(IsSearchEnabledProperty);
        set => SetValue(IsSearchEnabledProperty, value);
    }
}
