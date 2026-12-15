using DevExpress.Utils;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Core.ConditionalFormatting;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Editors.Settings;
using DevExpress.Xpf.Grid;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using HorizontalAlignment = System.Windows.HorizontalAlignment;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public class DynamicGridControlXpf
    {
        public static void GridControlDynamic(GridControl gridControl, DataTable dt)
        {
            DataControlBase.AllowInfiniteGridSize = true;
            TableView tableView = new();
            gridControl.View = tableView;
            if (tableView == null) return;

            gridControl.Columns.Clear();
            gridControl.Bands.Clear();
            gridControl.AutoGenerateColumns = AutoGenerateColumnsMode.None;
            tableView.AutoWidth = true;

            foreach (DataColumn key in dt.Columns)
            {
                var tag = key.ExtendedProperties["DataColumnTag"] as DataColumnTag;

                var gridColumn = new GridColumn
                {
                    FieldName = key.ColumnName,
                    Header = tag?.Caption ?? key.Caption,
                    ReadOnly = true,
                    AllowEditing = DefaultBoolean.False,
                    HorizontalHeaderContentAlignment = HorizontalAlignment.Center,
                };
                if (tag.Width > 0) { gridColumn.Width = tag.Width; } else { tableView.BestFitColumn(gridColumn); }
                gridControl.Columns.Add(gridColumn);
            }

            gridControl.ItemsSource = dt;
            gridControl.RefreshData();
        }

        public static void GridControlDynamicBind(GridControl gridControl, DataTable dt)
        {
            DataControlBase.AllowInfiniteGridSize = true;
            TableView tableView = new();
            gridControl.View = tableView;
            if (tableView == null) return;
            gridControl.Columns.Clear();
            gridControl.Bands.Clear();

            var bandDict = new Dictionary<string, GridControlBand>();
            gridControl.AutoGenerateColumns = AutoGenerateColumnsMode.None;
            tableView.AutoWidth = !dt.Columns.Cast<DataColumn>().Select(col => col.ExtendedProperties["DataColumnTag"] as DataColumnTag).Any(tag => tag?.Width != 0);
            var widthOnlyColumns = new List<(GridColumn column, double width)>();
            foreach (DataColumn key in dt.Columns)
            {
                var tag = key.ExtendedProperties["DataColumnTag"] as DataColumnTag;
                string bandName = tag?.Band?.Caption ?? "默认分组";

                if (!bandDict.ContainsKey(bandName))
                {
                    Style headerStyle = new(typeof(GridColumnHeaderBase));
                    var brush = new SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString(tag?.Band?.BackColor));
                    headerStyle.Setters.Add(new Setter(GridColumnHeaderBase.BackgroundProperty, brush));
                    var newBand = new GridControlBand
                    {
                        Header = bandName,
                        Fixed = ConvertFixedStyle(tag?.Band?.Fixed ?? FixedStyle.None),
                        HeaderStyle = headerStyle
                    };
                    gridControl.Bands.Add(newBand);
                    bandDict[bandName] = newBand;
                }

                var gridColumn = new GridColumn
                {
                    FieldName = key.ColumnName,
                    Header = tag?.Caption ?? key.ColumnName,
                    ReadOnly = true,
                    AllowEditing = DefaultBoolean.True,
                    HorizontalHeaderContentAlignment = HorizontalAlignment.Center,
                };
                if (tag?.Type != null) { gridColumn.EditSettings = DataTableEditMask(tag); }
                if (tag?.Total != null) { AddSummary(gridControl, tag); }
                if (tag.Width > 0) { gridColumn.Width = tag.Width; gridColumn.MinWidth = tag.Width; } else { tableView.BestFitColumn(gridColumn); }
                if (!tableView.AutoWidth && tag.Width == 0) { gridColumn.Width = 60; gridColumn.MinWidth = 60; }
                if (tag.WidthOnly > 0) { widthOnlyColumns.Add((gridColumn, tag.WidthOnly)); }
                bandDict[bandName].Columns.Add(gridColumn);
                if (tag is not null && tag.Band is not null && tag.Band.Search)
                {
                    tableView.ShowSearchPanelMode = DevExpress.Xpf.Grid.ShowSearchPanelMode.Always;
                    tableView.SearchPanelFindFilter = DevExpress.Data.Filtering.FilterCondition.Contains;
                    tableView.SearchPanelParseMode = DevExpress.Xpf.Editors.SearchPanelParseMode.And;
                    tableView.SearchPanelHorizontalAlignment = HorizontalAlignment.Stretch;
                    tableView.ShowSearchPanelFindButton = true;
                    tableView.ShowSearchPanelCloseButton = true;
                }
                if (tag is not null && tag.Band is not null && tag.Band.AutoColumn)
                {
                    tableView.BestFitModeOnSourceChange = BestFitMode.VisibleRows;
                    gridControl.AutoGenerateColumns = AutoGenerateColumnsMode.AddNew;
                    gridControl.AutoGeneratedColumns += (s, e) =>
                    {
                        var columnsToMove = gridControl.Columns.Cast<GridColumn>().ToList();
                        foreach (GridColumn column in columnsToMove)
                        {
                            if (bandDict[bandName].Columns.Contains(column)) { continue; }
                            bandDict[bandName].Columns.Add(column);
                        }
                        Visibility VisType = columnsToMove.Count == 1 ? Visibility.Hidden : Visibility.Visible;
                        gridControl.Dispatcher.BeginInvoke(new Action(() =>
                        {
                            tableView.BestFitColumns();
                            gridControl.Visibility = VisType;
                        }), DispatcherPriority.DataBind);
                    };
                }
            }
            foreach (var (column, width) in widthOnlyColumns)
            {
                column.Width = width;
                column.MinWidth = width;
                column.MaxWidth = width;
            }
            gridControl.ItemsSource = dt;
            tableView.BestFitColumns();
            gridControl.RefreshData();
        }
        public static void CardViewStyle(GridControl grid, int PageSize = 8)
        {
            var view = grid.View as TableView; view?.BestFitColumns();
            if (view != null)
            {
                view.ShowBandsPanel = false; view.AllowPaging = true; view.PageSize = PageSize;
                view.VerticalScrollbarVisibility = ScrollBarVisibility.Disabled;
                view.HorizontalScrollbarVisibility = ScrollBarVisibility.Disabled;
                grid.MinHeight = 263;
                grid.PreviewMouseWheel += (sender, e) =>
                {
                    e.Handled = true;
                    if (sender is UIElement element)
                    {
                        element.RaiseEvent(new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                        {
                            RoutedEvent = UIElement.MouseWheelEvent,
                            Source = sender
                        });
                    }
                };
            }
        }
        public static FormatCondition FormatCondition(string Expression, string ColorString, System.Windows.Media.Brush brushes)
        {
            return new FormatCondition
            {
                Expression = Expression,
                ApplyToRow = true,
                Format = new Format { Background = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(ColorString), Foreground = brushes }
            };
        }
        public static FormatCondition FormatCondition(string Expression, string ColorString, string Foreground)
        {
            return new FormatCondition
            {
                Expression = Expression,
                ApplyToRow = true,
                Format = new Format
                {
                    Background = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(ColorString),
                    Foreground = (System.Windows.Media.Brush)new BrushConverter().ConvertFromString(Foreground)
                }
            };
        }
        public static void Clolor(TableView view, List<FormatColor> formats)
        {
            view.FormatConditions.Clear();
            foreach (var item in formats) { view.FormatConditions.Add(FormatCondition(item.Expression, item.ColorString, item.Foreground)); }
        }

        private static TextEditSettings DataTableEditMask(DataColumnTag tag)
        {
            if (Type.GetType(tag.Type) == typeof(decimal))
            {
                return new TextEditSettings { Mask = "n2", MaskType = MaskType.Numeric, MaskUseAsDisplayFormat = true };
            }
            if (Type.GetType(tag.Type) == typeof(DateTime))
            {
                return new TextEditSettings { Mask = "yyyy-MM-dd HH:mm:ss", MaskType = MaskType.DateTime, MaskUseAsDisplayFormat = true };
            }
            return null;
        }
        public static void AddSummary(GridControl grid, DataColumnTag tag)
        {
            if (grid.View is not TableView view) return;
            view.ShowTotalSummary = true;
            grid.TotalSummary.Add(new GridSummaryItem()
            {
                FieldName = string.IsNullOrWhiteSpace(tag.Total.FieldName) ? tag.Caption : tag.Total.FieldName,
                SummaryType = DynamicGridControl.ConvertSummaryItemType(tag.Total.SummaryType),
                DisplayFormat = tag.Total.DisplayFormat
            });
        }
        private static DevExpress.Xpf.Grid.FixedStyle ConvertFixedStyle(FixedStyle style)
        {
            return style switch
            {
                FixedStyle.Left => DevExpress.Xpf.Grid.FixedStyle.Left,
                FixedStyle.Right => DevExpress.Xpf.Grid.FixedStyle.Right,
                _ => DevExpress.Xpf.Grid.FixedStyle.None
            };
        }
    }
}
