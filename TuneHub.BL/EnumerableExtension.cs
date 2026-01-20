
using System.Collections.ObjectModel;
using TuneHub.DAL.Entities;

namespace TuneHub.BL;

public static class EnumerableExtension
{
    public static ObservableCollection<T> ToObservableCollection<T>(this IEnumerable<T> source)
    {
       return new(source);
    }
}
