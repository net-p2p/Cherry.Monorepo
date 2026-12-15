using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.Editors.DateNavigator;
using DevExpress.Xpf.LayoutControl;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Binding = System.Windows.Data.Binding;
using Brush = System.Windows.Media.Brush;
using Brushes = System.Windows.Media.Brushes;
using Orientation = System.Windows.Controls.Orientation;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.EditControl
{
    public partial class EditControl : System.Windows.Controls.UserControl
    {
        public EditControl()
        {
            InitializeComponent();
        }
        public static EditControl CreateControl(EditControl control, Dictionary<string, EditList> fields)
        {
            control.Create(fields);
            return control;
        }
        public void Create(Dictionary<string, EditList> fields)
        {
            LayoutContainer.Children.Clear();

            // 外层垂直布局
            var outerGroup = new LayoutGroup
            {
                Orientation = Orientation.Vertical,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                VerticalAlignment = VerticalAlignment.Stretch
            };
            LayoutContainer.Children.Add(outerGroup);

            LayoutGroup currentRow = CreateNewRow();
            outerGroup.Children.Add(currentRow);

            foreach (var dict in fields)
            {
                string key = dict.Key;
                EditList field = dict.Value;
                if (field.Type == EditType.RowBreak)
                {
                    currentRow = CreateNewRow(field);
                    outerGroup.Children.Add(currentRow);
                    continue;
                }
                var item = new LayoutItem
                {
                    Label = field.Type == EditType.CheckBox || field.Type == EditType.SimpleButton || field.Type == EditType.SimpleButtonLoad ? null : field.Label,
                    Margin = new Thickness(2, 0, 0, 2),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                    LabelHorizontalAlignment = System.Windows.HorizontalAlignment.Right
                };
                // 不固定宽度，让 LayoutControl 自动分配
                var editor = CreateEditor(field);
                editor.HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch;
                item.Content = editor;
                if (!field.IsView) { item.Visibility = Visibility.Collapsed; }
                currentRow.Children.Add(item);
            }
        }
        public static FrameworkElement FindControlByLabel(EditControl control, string targetLabel)
        {
            return FindControlByLabel(control.LayoutContainer, targetLabel);
        }
        private static FrameworkElement FindControlByLabel(LayoutGroup group, string targetLabel)
        {
            foreach (var child in group.Children)
            {
                if (child is LayoutItem layoutItem)
                {
                    if ((layoutItem.Label as string) == targetLabel && layoutItem.Content is FrameworkElement fe)
                    {
                        return fe;
                    }
                }
                else if (child is LayoutGroup lg)
                {
                    var result = FindControlByLabel(lg, targetLabel);
                    if (result != null)
                        return result;
                }
            }
            return null;
        }
        public static LayoutItem FindControlByLabelItem(EditControl control, string targetLabel)
        {
            return FindControlByLabelItem(control.LayoutContainer, targetLabel);
        }
        private static LayoutItem FindControlByLabelItem(LayoutGroup group, string targetLabel)
        {
            foreach (var child in group.Children)
            {
                if (child is LayoutItem layoutItem)
                {
                    if ((layoutItem.Label as string) == targetLabel)
                    {
                        return layoutItem;
                    }
                }
                else if (child is LayoutGroup lg)
                {
                    var result = FindControlByLabelItem(lg, targetLabel);
                    if (result != null) return result;
                }
            }
            return null;
        }
        private static LayoutGroup CreateNewRow(EditList field = null)
        {
            var row = new LayoutGroup
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch,
                Height = double.NaN
            };
            if (field is not null && field.BindingPath is not null)
            {
                BindEditor(row, VisibilityProperty, field.BindingPath);
            }
            return row;
        }
        private static FrameworkElement CreateEditor(EditList field)
        {
            FrameworkElement editor = null;

            switch (field.Type)
            {
                case EditType.Text:
                case EditType.TextNumber:
                    var textEdit = new TextEdit { IsHitTestVisible = field.IsEnabled, IsTabStop = field.IsEnabled };
                    textEdit.EditValueChanged += Debounce(() => field.Command?.Execute(textEdit));
                    textEdit.KeyDown += (s, e) =>
                    {
                        if (e.Key == Key.Enter) { textEdit.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)); e.Handled = true; }
                    };
                    if (field.Type == EditType.TextNumber)
                    {
                        textEdit.MaskType = MaskType.Numeric;
                        textEdit.Mask = "f2";
                        textEdit.MaskUseAsDisplayFormat = true;
                    }
                    BindEditor(textEdit, TextEdit.EditValueProperty, field.BindingPath);
                    ApplyDisabledStyle(textEdit);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { textEdit.EditValue = field.DefaultValue; }
                    editor = textEdit;
                    break;
                case EditType.TextEnter:
                    var textEditEnter = new TextEdit { IsHitTestVisible = field.IsEnabled, IsTabStop = field.IsEnabled };
                    textEditEnter.KeyDown += (s, e) =>
                    {
                        if (e.Key == Key.Enter) { field.Command?.Execute(textEditEnter); e.Handled = true; }
                    };
                    BindEditor(textEditEnter, TextEdit.EditValueProperty, field.BindingPath);
                    ApplyDisabledStyle(textEditEnter);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { textEditEnter.EditValue = field.DefaultValue; }
                    editor = textEditEnter;
                    break;
                case EditType.ComboBox:
                case EditType.ComboBoxGroup:
                case EditType.ComboBoxMulti:
                case EditType.ComboBoxMultiGroup:
                    var combo = new ComboBoxEdit
                    {
                        IsHitTestVisible = field.IsEnabled,
                        IsTabStop = field.IsEnabled,
                        IsTextEditable = false,
                        ItemsSource = field.ItemsSource
                    };
                    if (field.Type == EditType.ComboBoxMulti || field.Type == EditType.ComboBoxMultiGroup) { combo.StyleSettings = new CheckedTokenComboBoxStyleSettings(); }
                    combo.EditValueChanged += Debounce(() => field.Command?.Execute(combo));
                    combo.KeyDown += (s, e) =>
                    {
                        if (e.Key == Key.Enter) { combo.MoveFocus(new TraversalRequest(FocusNavigationDirection.Next)); e.Handled = true; }
                    };
                    combo.Loaded += (s, e) => { if (combo.ItemsSource is string[] Items && Items.Length > 0 && combo.EditValue == null) { combo.EditValue = Items[0]; } };
                    BindEditor(combo, ComboBoxEdit.EditValueProperty, field.BindingPath);
                    ApplyDisabledStyle(combo);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { combo.EditValue = field.DefaultValue; }
                    editor = combo;
                    break;
                case EditType.Memo:
                    var memo = new TextEdit
                    {
                        IsHitTestVisible = field.IsEnabled,
                        IsTabStop = field.IsEnabled,
                        AcceptsReturn = true,
                        TextWrapping = TextWrapping.Wrap,
                        VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                        Height = 60,
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
                    };
                    memo.EditValueChanged += Debounce(() => field.Command?.Execute(memo));
                    BindEditor(memo, TextEdit.TextProperty, field.BindingPath);
                    ApplyDisabledStyle(memo);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { memo.EditValue = field.DefaultValue; }
                    editor = memo;
                    break;
                case EditType.Date:
                    var date = new DateEdit
                    {
                        IsHitTestVisible = field.IsEnabled,
                        IsTabStop = field.IsEnabled,
                        StyleSettings = new DateEditNavigatorStyleSettings()
                        {
                            SelectionView = ConvertCalendarView(field.Args)
                        }
                    };
                    var DateMask = ConvertCalendarViewMasK(field.Args);
                    date.DisplayFormatString = DateMask; date.Mask = DateMask;
                    date.EditValueChanged += Debounce(() => field.Command?.Execute(date));
                    date.Loaded += (s, e) =>
                    {
                        if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { date.EditValue = Convert.ToDateTime(field.DefaultValue); }
                        date.EditValue ??= DateTime.Now;
                    };
                    BindEditor(date, DateEdit.EditValueProperty, field.BindingPath);
                    ApplyDisabledStyle(date);
                    editor = date;
                    break;
                case EditType.CheckBox:
                    var check = new CheckEdit { Content = field.Label, IsHitTestVisible = field.IsEnabled, IsTabStop = field.IsEnabled };
                    check.EditValueChanged += Debounce(() => field.Command?.Execute(check));
                    BindEditor(check, CheckEdit.IsCheckedProperty, field.BindingPath);
                    ApplyDisabledStyle(check);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { check.EditValue = field.DefaultValue; }
                    editor = check;
                    break;
                case EditType.SimpleButton:
                case EditType.SimpleButtonLoad:
                    var Button = new SimpleButton { Content = field.Label, IsHitTestVisible = field.IsEnabled, IsTabStop = field.IsEnabled };
                    Button.Click += (s, e) => field.Command?.Execute(Button);
                    ApplyDisabledStyle(Button);
                    if (!string.IsNullOrWhiteSpace(field.DefaultValue)) { Button.Glyph = new BitmapImage(new Uri(field.DefaultValue)); }
                    editor = Button;
                    break;
            }
            return editor;
        }
        public static DateNavigatorCalendarView ConvertCalendarView(object style)
        {
            if (style is string s)
            {
                return s switch
                {
                    "Month" => DateNavigatorCalendarView.Month,
                    "Year" => DateNavigatorCalendarView.Year,
                    "Years" => DateNavigatorCalendarView.Years,
                    _ => DateNavigatorCalendarView.Month
                };
            }
            return DateNavigatorCalendarView.Month;
        }
        public static string ConvertCalendarViewMasK(object style)
        {
            if (style is string s)
            {
                return s switch
                {
                    "Month" => "yyyy-MM-dd",
                    "Year" => "yyyy-MM",
                    "Years" => "yyyy",
                    _ => "yyyy-MM-dd"
                };
            }
            return "yyyy-MM-dd";
        }
        public static EditValueChangedEventHandler Debounce(Action action, int milliseconds = 300)
        {
            DispatcherTimer timer = null;
            return (s, e) =>
            {
                if (timer != null) { timer.Stop(); timer = null; }
                timer = new DispatcherTimer
                {
                    Interval = TimeSpan.FromMilliseconds(milliseconds)
                };
                timer.Tick += (sender, args) =>
                {
                    timer.Stop();
                    timer = null;
                    action();
                };
                timer.Start();
            };
        }
        private static void BindEditor(FrameworkElement editor, DependencyProperty dp, string path)
        {
            if (string.IsNullOrEmpty(path)) return;
            var binding = new Binding(path)
            {
                Mode = BindingMode.TwoWay,
                UpdateSourceTrigger = UpdateSourceTrigger.PropertyChanged
            };
            editor.SetBinding(dp, binding);
        }
        public static void ApplyDisabledStyle(FrameworkElement editor)
        {
            if (editor.IsHitTestVisible) return;
            var bg = (Brush)new BrushConverter().ConvertFromString("#66BBDEFB");
            var fg = Brushes.Black;
            if (editor is TextEdit te) { te.Background = bg; te.Foreground = fg; te.IsTabStop = false; }
            else if (editor is ComboBoxEdit ce) { ce.Background = bg; ce.Foreground = fg; ce.IsTabStop = false; }
            else if (editor is MemoEdit me) { me.Background = bg; me.Foreground = fg; me.IsTabStop = false; }
            else if (editor is DateEdit de) { de.Background = bg; de.Foreground = fg; de.IsTabStop = false; }
            else if (editor is CheckEdit ch) { ch.Background = bg; ch.Foreground = fg; ch.IsTabStop = false; }
            else if (editor is SimpleButton btn) { btn.Background = bg; btn.Foreground = fg; btn.IsTabStop = false; }
        }
        public static void ApplyOpenStyle(FrameworkElement editor)
        {
            if (!editor.IsHitTestVisible) return;
            var bg = Brushes.Transparent;
            var fg = Brushes.Black;
            if (editor is TextEdit te) { te.Background = bg; te.Foreground = fg; te.IsTabStop = true; }
            else if (editor is ComboBoxEdit ce) { ce.Background = bg; ce.Foreground = fg; ce.IsTabStop = true; }
            else if (editor is MemoEdit me) { me.Background = bg; me.Foreground = fg; me.IsTabStop = true; }
            else if (editor is DateEdit de) { de.Background = bg; de.Foreground = fg; de.IsTabStop = true; }
            else if (editor is CheckEdit ch) { ch.Background = bg; ch.Foreground = fg; ch.IsTabStop = true; }
            else if (editor is SimpleButton btn) { btn.Background = bg; btn.Foreground = fg; btn.IsTabStop = true; }
        }
    }

    public enum EditType
    {
        Text,
        TextEnter,
        TextNumber,
        ComboBox,
        ComboBoxGroup,
        ComboBoxMulti,
        ComboBoxMultiGroup,
        Memo,
        Date,
        CheckBox,
        SimpleButton,
        SimpleButtonLoad,
        RowBreak
    }

    public class EditList
    {
        public string Label { get; set; }
        public string BindingPath { get; set; }
        public EditType Type { get; set; }
        public string[] ItemsSource { get; set; }
        public Dictionary<string, string[]> ItemsSourceGroup { get; set; }
        public bool IsEnabled { get; set; } = true;
        public bool IsView { get; set; } = true;
        public object Args { get; set; }
        public string DefaultValue { get; set; } = string.Empty;
        public System.Windows.Input.ICommand Command { get; set; }
    }


    public class EditValueChanged
    {
        public object EditValue { get; set; }
        public EditControl Control { get; set; }
    }
}
