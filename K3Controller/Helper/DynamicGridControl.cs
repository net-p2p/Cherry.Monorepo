using DevExpress.Utils;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.BandedGrid;
using DevExpress.XtraGrid.Views.Grid;
using System.Data;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public class DynamicGridControl
    {
        public static void GridControlDynamic(GridControl gridControl, DataTable dt)
        {
            var gridView = gridControl.MainView as GridView;
            gridView.Columns.Clear();
            gridView.OptionsView.ColumnAutoWidth = true;
            foreach (DataColumn key in dt.Columns)
            {
                var tag = key.ExtendedProperties["DataColumnTag"] as DataColumnTag;
                var gridColumn = gridView.Columns.AddVisible(key.ColumnName, key.ColumnName);
                if (tag.Width > 0) { gridColumn.Width = tag.Width; } else { gridColumn.BestFit(); }
                gridColumn.OptionsColumn.ReadOnly = true;
                gridColumn.OptionsColumn.AllowEdit = false;
                gridColumn.Caption = tag?.Caption ?? key.Caption;
                gridColumn.AppearanceHeader.BackColor = ColorTranslator.FromHtml("#386ccf");
                gridColumn.AppearanceHeader.ForeColor = Color.White;
                gridColumn.AppearanceHeader.Options.UseBackColor = true;
                gridColumn.AppearanceHeader.Options.UseForeColor = true;
                gridColumn.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
            }
            gridControl.DataSource = dt;
            gridControl.MainView = ConfigureGridView(gridView);
        }

        public static void GridControlDynamicBind(GridControl gridControl, DataTable dt)
        {
            var gridView = gridControl.MainView as BandedGridView;
            gridView.BeginUpdate();
            gridView.Columns.Clear(); gridView.Bands.Clear();
            gridView.OptionsView.ColumnAutoWidth = !dt.Columns.Cast<DataColumn>().Select(col => col.ExtendedProperties["DataColumnTag"] as DataColumnTag).Any(tag => tag?.Width != 0);
            var bandDict = new Dictionary<string, GridBand>();
            foreach (DataColumn key in dt.Columns)
            {
                var tag = key.ExtendedProperties["DataColumnTag"] as DataColumnTag;
                string bandName = tag?.Band.Caption ?? "默认分组";
                if (!bandDict.ContainsKey(bandName))
                {
                    var newBand = gridView.Bands.AddBand(bandName);
                    newBand.AppearanceHeader.BackColor = ColorTranslator.FromHtml(tag?.Band.BackColor ?? "#386ccf");
                    newBand.Fixed = (DevExpress.XtraGrid.Columns.FixedStyle)(tag?.Band.Fixed ?? FixedStyle.None);
                    newBand.AppearanceHeader.Options.UseBackColor = true;
                    newBand.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                    bandDict[bandName] = newBand;
                }
                var gridColumn = gridView.Columns.AddVisible(key.ColumnName, key.ColumnName);
                if (tag?.Type != null) { gridColumn.ColumnEdit = DataTableEditMask(tag); }
                if (tag.Width > 0) { gridColumn.Width = tag.Width; } else { gridColumn.BestFit(); }
                gridColumn.OptionsColumn.ReadOnly = true;
                gridColumn.OptionsColumn.AllowEdit = false;
                gridColumn.Caption = tag?.Caption ?? key.ColumnName;
                gridColumn.AppearanceHeader.BackColor = ColorTranslator.FromHtml("#386ccf");
                gridColumn.AppearanceHeader.ForeColor = Color.White;
                gridColumn.AppearanceHeader.Options.UseBackColor = true;
                gridColumn.AppearanceHeader.Options.UseForeColor = true;
                gridColumn.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                bandDict[bandName].Columns.Add(gridColumn);
            }
            gridControl.DataSource = dt;
            gridControl.MainView = ConfigureGridView(gridView);
            gridView.EndUpdate();
        }

        public static void GridViewDynamic(GridControl gridControl, ViewTag viewTag)
        {
            switch (gridControl.MainView)
            {
                case BandedGridView bandedGridView:
                    {
                        bandedGridView.BeginUpdate();
                        bandedGridView.Columns.Clear();
                        bandedGridView.Bands.Clear();
                        if (viewTag is not null)
                        {
                            bandedGridView.OptionsView.ColumnAutoWidth = viewTag.ColumnAutoWidth;
                            if (viewTag is BandGridViewTag bandGridViewTag)
                            {
                                foreach (var band in bandGridViewTag.Bands)
                                {
                                    var newBand = bandedGridView.Bands.AddBand(band.Caption ?? "默认分组");
                                    newBand.AppearanceHeader.BackColor = ColorTranslator.FromHtml(band.BackColor ?? "#386ccf");
                                    newBand.Fixed = ConvertFixedStyle(band.Fixed);
                                    newBand.AppearanceHeader.Options.UseBackColor = true;
                                    newBand.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
                                    newBand.OptionsBand.FixedWidth = band.FixedWidth;

                                    foreach (var pair in band.Columns)
                                    {
                                        newBand.Columns.Add(SetColumn(bandedGridView, pair.Key, pair.Value) as BandedGridColumn);
                                    }
                                }
                            }
                        }
                        ConfigureGridView(bandedGridView);
                        bandedGridView.EndUpdate();
                    }
                    break;
                case GridView gridView:
                    {
                        gridView.BeginUpdate();
                        gridView.Columns.Clear();
                        if (viewTag is not null)
                        {
                            gridView.OptionsView.ColumnAutoWidth = viewTag.ColumnAutoWidth;
                            if (viewTag is GridViewTag gridViewTag)
                            {
                                foreach (var pair in gridViewTag.Columns)
                                {
                                    SetColumn(gridView, pair.Key, pair.Value);
                                }
                            }
                        }
                        ConfigureGridView(gridView);
                        gridView.EndUpdate();
                    }
                    break;
            }

            static DevExpress.XtraGrid.Columns.GridColumn SetColumn(GridView gridView, string ColumnName, DataColumnTagNew tag)
            {
                var gridColumn = gridView.Columns.AddVisible(ColumnName, tag.Caption);
                if (tag.Type != null) gridColumn.ColumnEdit = DataTableEditMask(tag);
                if (tag.Width > 0) { gridColumn.MinWidth = tag.Width; gridColumn.Width = tag.Width; }
                gridColumn.BestFit();
                gridColumn.OptionsColumn.ReadOnly = true;
                gridColumn.OptionsColumn.AllowEdit = false;
                gridColumn.AppearanceHeader.BackColor = ColorTranslator.FromHtml("#386ccf");
                gridColumn.AppearanceHeader.ForeColor = Color.White;
                gridColumn.AppearanceHeader.Options.UseBackColor = true;
                gridColumn.AppearanceHeader.Options.UseForeColor = true;
                gridColumn.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
                return gridColumn;
            }
        }

        public static GridView ConfigureGridView(GridView gridView)
        {
            gridView.OptionsView.ShowGroupPanel = false; // 隐藏分组面板
            //gridView.OptionsBehavior.Editable = false; // 禁止编辑
            gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.RowSelect; // 按行选择
            gridView.OptionsView.EnableAppearanceOddRow = true;//奇数行颜色变化
            gridView.Appearance.OddRow.BackColor = ColorTranslator.FromHtml("#f1f9fb");//奇数行颜色设置
            gridView.OptionsView.EnableAppearanceEvenRow = true;//偶数行颜色变化
            gridView.Appearance.EvenRow.BackColor = ColorTranslator.FromHtml("#e5e5fd");
            gridView.OptionsView.ShowIndicator = false; // 隐藏行选择指示器
            gridView.Appearance.HeaderPanel.BackColor = ColorTranslator.FromHtml("#3a6ad4"); // 表头背景色
            gridView.Appearance.HeaderPanel.ForeColor = Color.Black; // 表头字体颜色
            gridView.Appearance.HeaderPanel.TextOptions.HAlignment = HorzAlignment.Center; // 表头水平居中
            gridView.OptionsView.ShowGroupedColumns = true;

            gridView.OptionsBehavior.Editable = true; //允许编辑
            //gridView.OptionsSelection.MultiSelect = false;
            //gridView.OptionsSelection.MultiSelectMode = GridMultiSelectMode.CellSelect;
            gridView.OptionsClipboard.CopyColumnHeaders = DefaultBoolean.False;

            return gridView;
        }
        private static RepositoryItemTextEdit DataTableEditMask(DataColumnTag tag)
        {
            if (Type.GetType(tag.Type) == typeof(decimal))
            {
                return new RepositoryItemTextEdit { Mask = { MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric, EditMask = "n2", UseMaskAsDisplayFormat = true } };
            }
            if (Type.GetType(tag.Type) == typeof(DateTime))
            {
                return new RepositoryItemTextEdit { Mask = { MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime, EditMask = "yyyy-MM-dd HH:mm:ss", UseMaskAsDisplayFormat = true } };
            }
            return null;
        }

        private static RepositoryItemTextEdit DataTableEditMask(DataColumnTagNew tag)
        {
            if (Type.GetType(tag.Type) == typeof(decimal))
            {
                return new RepositoryItemTextEdit { Mask = { MaskType = DevExpress.XtraEditors.Mask.MaskType.Numeric, EditMask = "n2", UseMaskAsDisplayFormat = true } };
            }
            else if (Type.GetType(tag.Type) == typeof(DateTime))
            {
                return new RepositoryItemTextEdit { Mask = { MaskType = DevExpress.XtraEditors.Mask.MaskType.DateTime, EditMask = "yyyy-MM-dd HH:mm:ss", UseMaskAsDisplayFormat = true } };
            }
            return null;
        }
        public static DataTable DataTableLoadDict(Dictionary<string, string> columns)
        {
            DataTable dataTable = new();
            foreach (var kvp in columns)
            {
                var col = dataTable.Columns.Add(kvp.Key);
                col.Caption = kvp.Value;
            }
            return dataTable;
        }

        public static DataTable DataTableLoadDict(Dictionary<string, DataColumnTag> columns)
        {
            DataTable dataTable = new();
            foreach (var kvp in columns)
            {
                string type = kvp.Value?.Type ?? "System.String";
                var col = dataTable.Columns.Add(kvp.Key, Type.GetType(type));
                col.ExtendedProperties["DataColumnTag"] = kvp.Value;
            }
            return dataTable;
        }

        private static DevExpress.XtraGrid.Columns.FixedStyle ConvertFixedStyle(FixedStyle style)
        {
            return style switch
            {
                FixedStyle.MiddleLeft => DevExpress.XtraGrid.Columns.FixedStyle.MiddleLeft,
                FixedStyle.Left => DevExpress.XtraGrid.Columns.FixedStyle.Left,
                FixedStyle.Right => DevExpress.XtraGrid.Columns.FixedStyle.Right,
                _ => DevExpress.XtraGrid.Columns.FixedStyle.None
            };
        }
        public static DevExpress.Data.SummaryItemType ConvertSummaryItemType(SummaryType type)
        {
            return type switch
            {
                SummaryType.Sum => DevExpress.Data.SummaryItemType.Sum,
                SummaryType.Count => DevExpress.Data.SummaryItemType.Count,
                SummaryType.Avg => DevExpress.Data.SummaryItemType.Average,
                SummaryType.Min => DevExpress.Data.SummaryItemType.Min,
                SummaryType.Max => DevExpress.Data.SummaryItemType.Max,
                _ => DevExpress.Data.SummaryItemType.None
            };
        }
    }

    public class DataTableLoad
    {
        public Dictionary<string, DataColumnTag> Left { get; set; }
        public Dictionary<string, DataColumnTag> Right { get; set; }
    }

    public class DataColumnTag
    {
        public string Caption { get; set; }
        public string FieldName { get; set; }
        public int Width { get; set; }
        public int WidthOnly { get; set; }
        public string Type { get; set; }
        public Total Total { get; set; }
        public List<FormatColor> FormatColor { get; set; }
        public BandColumnTag Band { get; set; }
    }

    public class BandColumnTag
    {
        public string Caption { get; set; }
        public string BackColor { get; set; }
        public FixedStyle Fixed { get; set; }
        public BandColumnStyle Style { get; set; }
        public bool Search { get; set; }
        public bool AutoColumn { get; set; }
    }

    public class BandColumnStyle
    {
        public bool BestFit { get; set; }
        public bool ShowBand { get; set; }
    }
    public class Total
    {
        public string FieldName { get; set; }
        public SummaryType SummaryType { get; set; }
        public string DisplayFormat { get; set; }
    }
    public class FormatColor
    {
        public string Expression { get; set; }
        public string ColorString { get; set; }
        public string Foreground { get; set; }
    }
    public enum FixedStyle
    {
        None, Left, Right, MiddleLeft
    }
    public enum SummaryType
    {
        Sum, Count, Avg, Min, Max
    }

    #region 颠倒方案

    public class DataColumnTagNew
    {
        public string Caption { get; set; }
        public int Width { get; set; }
        public string Type { get; set; }
    }

    public class BandColumnTagNew
    {
        public string Caption { get; set; }
        public string BackColor { get; set; }
        public FixedStyle Fixed { get; set; }
        public bool FixedWidth { get; set; }
        public Dictionary<string, DataColumnTagNew> Columns { get; set; }
    }

    public class ViewTag
    {
        public bool ColumnAutoWidth { get; set; }
    }

    public class GridViewTag : ViewTag
    {
        public Dictionary<string, DataColumnTagNew> Columns { get; set; }
    }

    public class BandGridViewTag : ViewTag
    {
        public List<BandColumnTagNew> Bands { get; set; }
    }

    public class ViewTagLsit
    {
        public Newtonsoft.Json.Linq.JObject Tag { get; set; }
        public List<Newtonsoft.Json.Linq.JObject> Views { get; set; }

        public GridViewTag GetView(int i) => Views[i].ToObject<GridViewTag>();

        public BandGridViewTag GetBandView(int i) => Views[i].ToObject<BandGridViewTag>();

        public T GetTag<T>() => Tag.ToObject<T>();
    }

    #endregion
}
