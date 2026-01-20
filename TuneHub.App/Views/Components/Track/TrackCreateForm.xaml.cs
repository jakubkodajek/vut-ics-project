namespace TuneHub.App.Views.Components.Track;

using TuneHub.DAL.Enums;


public partial class TrackCreateForm : ContentView
{
    public TrackCreateForm()
    {
        InitializeComponent();
    }

    public static readonly BindableProperty NewTrackNameProperty =
        BindableProperty.Create(nameof(NewTrackName), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackName
    {
        get => (string)GetValue(NewTrackNameProperty);
        set => SetValue(NewTrackNameProperty, value);
    }

    public static readonly BindableProperty NewTrackDescriptionProperty =
        BindableProperty.Create(nameof(NewTrackDescription), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackDescription
    {
        get => (string)GetValue(NewTrackDescriptionProperty);
        set => SetValue(NewTrackDescriptionProperty, value);
    }

    public static readonly BindableProperty NewTrackArtUrlProperty =
        BindableProperty.Create(nameof(NewTrackArtUrl), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackArtUrl
    {
        get => (string)GetValue(NewTrackArtUrlProperty);
        set => SetValue(NewTrackArtUrlProperty, value);
    }

    public static readonly BindableProperty NewTrackArtistProperty =
        BindableProperty.Create(nameof(NewTrackArtist), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackArtist
    {
        get => (string)GetValue(NewTrackArtistProperty);
        set => SetValue(NewTrackArtistProperty, value);
    }

    public static readonly BindableProperty NewTrackDurationProperty =
        BindableProperty.Create(nameof(NewTrackDuration), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackDuration
    {
        get => (string)GetValue(NewTrackDurationProperty);
        set => SetValue(NewTrackDurationProperty, value);
    }

    public static readonly BindableProperty NewTrackUrlProperty =
        BindableProperty.Create(nameof(NewTrackUrl), typeof(string), typeof(TrackCreateForm), string.Empty);

    public string NewTrackUrl
    {
        get => (string)GetValue(NewTrackUrlProperty);
        set => SetValue(NewTrackUrlProperty, value);
    }

    public static readonly BindableProperty SelectedCategoryProperty =
        BindableProperty.Create(nameof(SelectedCategory), typeof(Category), typeof(TrackCreateForm), default(Category));

    public Category SelectedCategory
    {
        get => (Category)GetValue(SelectedCategoryProperty);
        set => SetValue(SelectedCategoryProperty, value);
    }

    public static readonly BindableProperty AvailableCategoriesProperty =
        BindableProperty.Create(nameof(AvailableCategories), typeof(List<Category>), typeof(TrackCreateForm), new List<Category>());

    public List<Category> AvailableCategories
    {
        get => (List<Category>)GetValue(AvailableCategoriesProperty);
        set => SetValue(AvailableCategoriesProperty, value);
    }

    public static readonly BindableProperty CreateTrackCommandProperty =
        BindableProperty.Create(nameof(CreateTrackCommand), typeof(Command), typeof(TrackCreateForm));

    public Command CreateTrackCommand
    {
        get => (Command)GetValue(CreateTrackCommandProperty);
        set => SetValue(CreateTrackCommandProperty, value);
    }
}
