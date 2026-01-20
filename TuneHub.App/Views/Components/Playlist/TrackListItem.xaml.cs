using System.Windows.Input;

namespace TuneHub.App.Views.Components.Playlist;

public partial class TrackListItem : ContentView
{
    public TrackListItem()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty IconProperty =
        BindableProperty.Create(nameof(Icon), typeof(string), typeof(TrackListItem), default(string));

    public string Icon
    {
        get => (string)GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(TrackListItem), default(string));

    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty ArtistsProperty =
        BindableProperty.Create(nameof(Artists), typeof(string), typeof(TrackListItem), default(string));

    public string Artists
    {
        get => (string)GetValue(ArtistsProperty);
        set => SetValue(ArtistsProperty, value);
    }

    public static readonly BindableProperty CategoryProperty =
        BindableProperty.Create(nameof(Category), typeof(string), typeof(TrackListItem), default(string));

    public string Category
    {
        get => (string)GetValue(CategoryProperty);
        set => SetValue(CategoryProperty, value);
    }

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(string), typeof(TrackListItem), default(string));

    public string Duration
    {
        get => (string)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly BindableProperty OpenUrlCommandProperty =
        BindableProperty.Create(nameof(OpenUrlCommand), typeof(ICommand), typeof(TrackListItem), default(ICommand));

    public ICommand OpenUrlCommand
    {
        get => (ICommand)GetValue(OpenUrlCommandProperty);
        set => SetValue(OpenUrlCommandProperty, value);
    }
}
