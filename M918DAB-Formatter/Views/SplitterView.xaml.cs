using System.Windows;
using System.Windows.Controls;

using M918DAB_Formatter.ViewModels;

namespace M918DAB_Formatter.Views;

public sealed partial class SplitterView : UserControl
{
    private const double MinFileColumnWidth = 120;
    private const double SpaceAroundColumns = 18;

    public SplitterView()
    {
        InitializeComponent();
        DataContextChanged += SplitterView_DataContextChanged;
    }

    private void SplitterView_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is MainViewModel viewModel)
            viewModel.Splitter.SelectedRows = FilesListView.SelectedItems;
    }

    private void FilesListView_ContextMenuOpening(object sender, ContextMenuEventArgs e) => e.Handled = FilesListView.SelectedItems.Count == 0;

    private void FilesListView_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        if (e.ViewportWidthChange != 0)
            FitFileColumn(e.ViewportWidth);
    }

    private void FitFileColumn(double availableWidth)
    {
        var otherColumns = ((GridView)FilesListView.View).Columns.Where(column => column != FileColumn);
        FileColumn.Width = Math.Max(MinFileColumnWidth, availableWidth - SpaceAroundColumns - otherColumns.Sum(column => column.ActualWidth));
    }
}
