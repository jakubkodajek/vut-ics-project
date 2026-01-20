using System.Globalization;
using TuneHub.App.ViewModels;
using TuneHub.App.Views.Components.Track;

namespace TuneHub.App.Converters;

public class TrackViewTypeToViewConverter : IValueConverter
{
    public DataTemplate? NoneSelectedTemplate { get; set; }
    public DataTemplate? CreateTemplate { get; set; }
    public DataTemplate? DetailTemplate { get; set; }
    public DataTemplate? EditTemplate { get; set; }

    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            TrackViewType.NoneSelected => new NoTrackSelected(),
            TrackViewType.Create => new TrackCreateForm(),
            TrackViewType.Detail => new TrackSelectedView(),
            TrackViewType.Edit => new TrackEditForm(),
            TrackViewType.AddToPlaylist => new AddToPlaylistView(),
            _ => new NoTrackSelected()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => throw new NotImplementedException();
}
