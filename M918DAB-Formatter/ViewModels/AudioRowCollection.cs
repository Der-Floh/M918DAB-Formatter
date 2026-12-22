using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;

namespace M918DAB_Formatter.ViewModels;

/// <summary>Notifies the list once per change instead of once per file, which keeps folders with many files quick.</summary>
public sealed class AudioRowCollection : ObservableCollection<AudioRow>
{
    private readonly Dictionary<string, int> _indexes = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>Adds rows. Files that are already listed get the new row in place of the old one.</summary>
    /// <returns>The number of files that weren't listed before.</returns>
    public int AddRows(IReadOnlyList<AudioRow> rows)
    {
        if (rows is null)
            throw new ArgumentNullException(nameof(rows));

        var countBefore = Count;
        foreach (var row in rows)
        {
            if (_indexes.TryGetValue(row.File.FullPath, out var index))
                Items[index] = row;
            else
                Append(row);
        }

        NotifyListChanged();
        return Count - countBefore;
    }

    public void RemoveRows(IReadOnlyCollection<AudioRow> rows)
    {
        if (rows is null)
            throw new ArgumentNullException(nameof(rows));

        var removed = new HashSet<AudioRow>(rows);
        List<AudioRow> kept = [.. Items.Where(row => !removed.Contains(row))];
        Items.Clear();
        _indexes.Clear();
        foreach (var row in kept)
            Append(row);

        NotifyListChanged();
    }

    protected override void ClearItems()
    {
        _indexes.Clear();
        base.ClearItems();
    }

    private void Append(AudioRow row)
    {
        _indexes.Add(row.File.FullPath, Items.Count);
        Items.Add(row);
    }

    private void NotifyListChanged()
    {
        OnPropertyChanged(new PropertyChangedEventArgs(nameof(Count)));
        OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
    }
}
