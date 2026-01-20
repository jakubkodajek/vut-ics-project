using TuneHub.DAL.Enums;

namespace TuneHub.App.Views.Components.Track;

public partial class TrackSelectedView : ContentView
{
    public TrackSelectedView()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty TrackNameProperty =
        BindableProperty.Create(nameof(TrackName), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string TrackName
    {
        get => (string)GetValue(TrackNameProperty);
        set => SetValue(TrackNameProperty, value);
    }

    public static readonly BindableProperty DescriptionProperty =
        BindableProperty.Create(nameof(Description), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string Description
    {
        get => (string)GetValue(DescriptionProperty);
        set => SetValue(DescriptionProperty, value);
    }

    public static readonly BindableProperty ArtUrlProperty =
        BindableProperty.Create(nameof(ArtUrl), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string ArtUrl
    {
        get => (string)GetValue(ArtUrlProperty);
        set => SetValue(ArtUrlProperty, value);
    }

    public static readonly BindableProperty ArtistProperty =
        BindableProperty.Create(nameof(Artist), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string Artist
    {
        get => (string)GetValue(ArtistProperty);
        set => SetValue(ArtistProperty, value);
    }

    public static readonly BindableProperty DurationProperty =
        BindableProperty.Create(nameof(Duration), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string Duration
    {
        get => (string)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }

    public static readonly BindableProperty UrlProperty =
        BindableProperty.Create(nameof(Url), typeof(string), typeof(TrackSelectedView), string.Empty);

    public string Url
    {
        get => (string)GetValue(UrlProperty);
        set => SetValue(UrlProperty, value);
    }

    public static readonly BindableProperty CategoryProperty =
        BindableProperty.Create(nameof(Category), typeof(Category), typeof(TrackSelectedView), default(Category));

    public Category Category
    {
        get => (Category)GetValue(CategoryProperty);
        set => SetValue(CategoryProperty, value);
    }
}
