using System.Globalization;
using TuneHub.App.ViewModels;
using TuneHub.App.Views.Components.Playlist;

namespace TuneHub.App.Converters;

public class ViewTypeToViewConverter : IValueConverter
{
    public DataTemplate? NoneSelectedTemplate { get; set; }
    public DataTemplate? CreateTemplate { get; set; }
    public DataTemplate? DetailTemplate { get; set; }
    public DataTemplate? EditTemplate { get; set; }
    public DataTemplate? AllSongsTemplate { get; set; }

    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        return value switch
        {
            PlaylistViewType.NoneSelected => new NoPlaylistSelected(),
            PlaylistViewType.Create => new PlaylistCreateForm(),
            PlaylistViewType.Detail => new PlaylistSelectedView(),
            PlaylistViewType.Edit => new PlaylistEditForm(),
            PlaylistViewType.AllSongs => new AllSongsView(),
            _ => new NoPlaylistSelected()
        };
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) => throw new NotImplementedException();
}
