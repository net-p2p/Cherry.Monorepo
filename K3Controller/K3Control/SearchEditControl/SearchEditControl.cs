using DevExpress.Xpf.Core;
using DevExpress.Xpf.Editors;
using DevExpress.Xpf.LayoutControl;
using DevExpress.XtraBars;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Application = System.Windows.Application;
using Brushes = System.Windows.Media.Brushes;
using FontFamily = System.Windows.Media.FontFamily;
using Orientation = System.Windows.Controls.Orientation;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.SearchEditControl
{
    public class SearchEditControl : ContentControl
    {
        static SearchEditControl()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(SearchEditControl),
                new FrameworkPropertyMetadata(typeof(SearchEditControl)));
        }
        public SearchEditControl()
        {
            Loaded += (s, e) => GenerateControls();
        }

        #region Items Property
        public ObservableCollection<SearchEditItemViewModel> Items
        {
            get => (ObservableCollection<SearchEditItemViewModel>)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        public static readonly DependencyProperty ItemsProperty =
            DependencyProperty.Register(nameof(Items), typeof(ObservableCollection<SearchEditItemViewModel>),
                typeof(SearchEditControl), new PropertyMetadata(new ObservableCollection<SearchEditItemViewModel>(), OnItemsChanged));

        private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SearchEditControl ctrl)
                ctrl.GenerateControls();
        }
        #endregion

        #region IsExpanded Property
        public bool IsExpanded
        {
            get => (bool)GetValue(IsExpandedProperty);
            set => SetValue(IsExpandedProperty, value);
        }

        public static readonly DependencyProperty IsExpandedProperty =
            DependencyProperty.Register(nameof(IsExpanded), typeof(bool),
                typeof(SearchEditControl), new PropertyMetadata(false, OnExpandChanged));

        private static void OnExpandChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is SearchEditControl ctrl)
                ctrl.GenerateControls();
        }
        #endregion

        #region 全局数据源
        public ObservableCollection<SearchEditOption> TypeItems
        {
            get => (ObservableCollection<SearchEditOption>)GetValue(TypeItemsProperty);
            set => SetValue(TypeItemsProperty, value);
        }

        public static readonly DependencyProperty TypeItemsProperty =
            DependencyProperty.Register(nameof(TypeItems), typeof(ObservableCollection<SearchEditOption>),
                typeof(SearchEditControl), new PropertyMetadata(new ObservableCollection<SearchEditOption>()));

        public Dictionary<string, ObservableCollection<SearchEditOption>> ConditionMap
        {
            get => (Dictionary<string, ObservableCollection<SearchEditOption>>)GetValue(ConditionMapProperty);
            set => SetValue(ConditionMapProperty, value);
        }

        public static readonly DependencyProperty ConditionMapProperty =
            DependencyProperty.Register(nameof(ConditionMap), typeof(Dictionary<string, ObservableCollection<SearchEditOption>>),
                typeof(SearchEditControl), new PropertyMetadata(new Dictionary<string, ObservableCollection<SearchEditOption>>()));

        public Dictionary<string, SearchEditOption> InputMap
        {
            get => (Dictionary<string, SearchEditOption>)GetValue(InputMapMapProperty);
            set => SetValue(InputMapMapProperty, value);
        }

        public static readonly DependencyProperty InputMapMapProperty =
            DependencyProperty.Register(nameof(InputMap), typeof(Dictionary<string, SearchEditOption>),
                typeof(SearchEditControl), new PropertyMetadata(new Dictionary<string, SearchEditOption>()));
        #endregion

        #region Command Properties
        public ICommand SearchCommand
        {
            get => (ICommand)GetValue(SearchCommandProperty);
            set => SetValue(SearchCommandProperty, value);
        }

        public static readonly DependencyProperty SearchCommandProperty =
            DependencyProperty.Register(nameof(SearchCommand), typeof(ICommand),
                typeof(SearchEditControl), new PropertyMetadata(null));

        public ICommand SaveCommand
        {
            get => (ICommand)GetValue(SaveCommandProperty);
            set => SetValue(SaveCommandProperty, value);
        }

        public static readonly DependencyProperty SaveCommandProperty =
            DependencyProperty.Register(nameof(SaveCommand), typeof(ICommand),
                typeof(SearchEditControl), new PropertyMetadata(null));

        public ICommand ResetCommand
        {
            get => (ICommand)GetValue(ResetCommandProperty);
            set => SetValue(ResetCommandProperty, value);
        }

        public static readonly DependencyProperty ResetCommandProperty =
            DependencyProperty.Register(nameof(ResetCommand), typeof(ICommand),
                typeof(SearchEditControl), new PropertyMetadata(null));
        #endregion

        private LayoutGroup _container;
        private ObservableCollection<SearchEditItemViewModel> _popupItems;

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            _container = GetTemplateChild("SearchEditContainerGroup") as LayoutGroup;
            GenerateControls();
        }

        private void GenerateControls()
        {
            if (_container == null || Items == null)
                return;

            _container.Children.Clear();
            _container.Orientation = Orientation.Vertical;

            int maxRows = IsExpanded ? int.MaxValue : 1;
            int rowCount = 0;

            for (int i = 0; i < Items.Count; i += 2)
            {
                if (rowCount >= maxRows)
                    break;

                var row = new LayoutGroup
                {
                    Orientation = Orientation.Horizontal,
                    Margin = new Thickness(2),
                    HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                    VerticalAlignment = VerticalAlignment.Top
                };

                row.Children.Add(CreateItemControl(Items[i]));
                if (i + 1 < Items.Count)
                    row.Children.Add(CreateItemControl(Items[i + 1]));

                _container.Children.Add(row);

                if (rowCount == 0)
                {
                    // 搜索按钮
                    var searchBtn = new SimpleButton
                    {
                        Width = 30,
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        Margin = new Thickness(2),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        Glyph = new CroppedBitmap(
                            (BitmapSource)Application.Current.Resources["KdUiBlue"],
                            new Int32Rect(338, 1159, 29, 27)
                        )
                    };
                    searchBtn.Click += (s, e) => SearchCommand?.Execute(null);
                    row.Children.Add(searchBtn);

                    // 设置按钮
                    var settingBtn = new SimpleButton
                    {
                        Width = 30,
                        Background = Brushes.Transparent,
                        BorderThickness = new Thickness(0),
                        Margin = new Thickness(2),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        Glyph = new CroppedBitmap(
                            (BitmapSource)Application.Current.Resources["KdUiBlue"],
                            new Int32Rect(374, 1157, 30, 31)
                        )
                    };

                    var popup = new Popup
                    {
                        PlacementTarget = settingBtn,
                        Placement = PlacementMode.Left,
                        HorizontalOffset = 30,
                        VerticalOffset = 30,
                        StaysOpen = false,
                        AllowsTransparency = true,
                        PopupAnimation = PopupAnimation.Fade,
                        Child = new Border
                        {
                            Background = Brushes.White,
                            BorderBrush = Brushes.Gray,
                            BorderThickness = new Thickness(1),
                            CornerRadius = new CornerRadius(8),
                            Padding = new Thickness(10),
                            Child = new StackPanel
                            {
                                Orientation = Orientation.Vertical
                            }
                        }
                    };

                    var stack = (StackPanel)((Border)popup.Child).Child;

                    var buttonPanel = new StackPanel
                    {
                        Orientation = Orientation.Horizontal,
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Right,
                        Margin = new Thickness(0, 10, 0, 0)
                    };

                    var addBtn = new SimpleButton
                    {
                        Content = "新增",
                        Foreground = Brushes.White,
                        Margin = new Thickness(0, 0, 5, 0)
                    };
                    addBtn.Click += (s, e) => _popupItems.Add(new SearchEditItemViewModel());

                    var okBtn = new SimpleButton
                    {
                        Content = "确定",
                        Foreground = Brushes.White,
                        Margin = new Thickness(0, 0, 5, 0)
                    };
                    okBtn.Click += (s, e) =>
                    {
                        Items.Clear();
                        foreach (var item in _popupItems) Items.Add(CloneItem(item));
                        popup.IsOpen = false;
                        GenerateControls();
                        SearchCommand?.Execute(null);
                    };

                    var cancelBtn = new SimpleButton
                    {
                        Content = "取消",
                        Foreground = Brushes.White,
                        Margin = new Thickness(0, 0, 5, 0)
                    };
                    cancelBtn.Click += (s, e) => popup.IsOpen = false;

                    buttonPanel.Children.Add(addBtn);
                    buttonPanel.Children.Add(okBtn);
                    buttonPanel.Children.Add(cancelBtn);

                    settingBtn.Click += (s, e) =>
                    {
                        _popupItems = new ObservableCollection<SearchEditItemViewModel>(Items.Select(CloneItem));
                        stack.Children.Clear();
                        Dictionary<SearchEditItemViewModel, LayoutGroup> itemControls = new();
                        _popupItems.CollectionChanged += (s1, e1) =>
                        {
                            if (e1.NewItems != null)
                            {
                                foreach (SearchEditItemViewModel newItem in e1.NewItems)
                                {
                                    newItem.SelectedType = Items.First().SelectedType;
                                    newItem.SelectedCondition = Items.First().SelectedCondition;
                                    var group = CreateItemGroupForPopup(newItem, popup);
                                    stack.Children.Insert(stack.Children.Count - 1, group);
                                    itemControls[newItem] = group;
                                }
                            }
                            if (e1.OldItems != null)
                            {
                                foreach (SearchEditItemViewModel oldItem in e1.OldItems)
                                {
                                    if (itemControls.TryGetValue(oldItem, out var group))
                                    {
                                        stack.Children.Remove(group);
                                        itemControls.Remove(oldItem);
                                    }
                                }
                            }
                        };
                        foreach (var item in _popupItems)
                        {
                            var itemgroup = CreateItemGroupForPopup(item, popup);
                            stack.Children.Add(itemgroup);
                            itemControls[item] = itemgroup;
                        }
                        stack.Children.Add(buttonPanel);
                        popup.IsOpen = true;
                    };
                    row.Children.Add(settingBtn);

                    // 保存按钮
                    var saveTextBtn = new SimpleButton
                    {
                        Content = "保存",
                        Style = (Style)Application.Current.Resources["HyperlinkButtonStyle"],
                    };
                    saveTextBtn.Click += (s, e) => SaveCommand?.Execute(null);
                    row.Children.Add(saveTextBtn);

                    // 重置按钮
                    var resetTextBtn = new SimpleButton
                    {
                        Content = "重置",
                        Style = (Style)Application.Current.Resources["HyperlinkButtonStyle"],
                    };
                    resetTextBtn.Click += (s, e) => ResetCommand?.Execute(null);
                    row.Children.Add(resetTextBtn);

                    if (Items.Count > 2)
                    {
                        var toggleBtn = new SimpleButton
                        {
                            Width = 30,
                            Background = Brushes.Transparent,
                            BorderThickness = new Thickness(0),
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Left
                        };
                        var source = (ImageSource)Application.Current.Resources["KdUiBlue"];
                        Int32Rect rect = IsExpanded
                            ? new Int32Rect(63, 1194, 14, 14)
                            : new Int32Rect(18, 1193, 15, 15);
                        toggleBtn.Glyph = new CroppedBitmap((BitmapSource)source, rect);
                        toggleBtn.Click += (s, e) => IsExpanded = !IsExpanded;
                        row.Children.Add(toggleBtn);
                    }
                }

                rowCount++;
            }
        }

        private LayoutGroup CreateItemGroupForPopup(SearchEditItemViewModel item, Popup popup)
        {
            var innerGroup = CreateItemControl(item);

            var grid = new Grid { Margin = new Thickness(0, 2, 0, 2) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            Grid.SetColumn(innerGroup, 0);
            grid.Children.Add(innerGroup);

            var delBtn = new SimpleButton
            {
                Content = "删除",
                Margin = new Thickness(5, 0, 0, 0),
                Padding = new Thickness(5, 0, 5, 0),
                Width = 30,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left
            };
            var source = (ImageSource)Application.Current.Resources["KdUiBlue"];
            Int32Rect rect = new(108, 1166, 19, 18);
            delBtn.Glyph = new CroppedBitmap((BitmapSource)source, rect);

            delBtn.Click += (s, e) =>
            {
                if (_popupItems.Count == 1)
                {
                    bool old = popup.StaysOpen;
                    popup.StaysOpen = true;
                    ThemedMessageBox.Show("消息提示", text: "最少存在一个搜索条件！", MessageBoxButton.OK);
                    popup.StaysOpen = old;
                    return;
                }
                if (_popupItems.Contains(item)) _popupItems.Remove(item);
            };

            Grid.SetColumn(delBtn, 1);
            grid.Children.Add(delBtn);

            return new LayoutGroup
            {
                Orientation = Orientation.Horizontal,
                Children = { grid }
            };
        }

        private LayoutGroup CreateItemControl(SearchEditItemViewModel item)
        {
            const double editorHeight = 28;

            var group = new LayoutGroup
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(2),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top
            };

            var typeCombo = new FilterComboBoxEdit.FilterComboBoxEdit
            {
                Width = 100,
                Height = editorHeight,
                ItemsSource = TypeItems.Select(x => x.Value),
                FontFamily = new FontFamily("Microsoft YaHei"),
                SelectedItem = item.SelectedType.Value,
                FilterType = item.SelectedType
            };
            var conditionCombo = new FilterComboBoxEdit.FilterComboBoxEdit
            {
                Width = 100,
                Height = editorHeight,
                FontFamily = new FontFamily("Microsoft YaHei"),
                SelectedItem = item.SelectedCondition.Value,
                FilterType = item.SelectedCondition
            };
            var textEdit = CreateEditorByDbType(item, editorHeight);

            typeCombo.SelectedIndexChanged += (s, e) =>
            {
                var selectedItem = typeCombo.SelectedItem as string;
                var selectedType = TypeItems.FirstOrDefault(x => x.Value.ToString() == selectedItem);
                item.SelectedType = selectedType;
                typeCombo.FilterType = selectedType;
                if (selectedType != null && ConditionMap.TryGetValue(selectedItem, out var conds))
                {
                    conditionCombo.ItemsSource = conds.Select(x => x.Value);
                    conditionCombo.FilterTypeList = conds.ToList();
                }
                if (selectedType != null && InputMap.TryGetValue(selectedItem, out var inconds))
                {
                    item.InputValue = inconds;
                    int index = group.Children.IndexOf(textEdit);
                    if (index >= 0)
                    {
                        group.Children.RemoveAt(index);
                        textEdit = CreateEditorByDbType(item, editorHeight);
                        group.Children.Insert(index, textEdit);
                    }
                }
            };
            conditionCombo.SelectedIndexChanged += (s, e) =>
            {
                var selectedItem = conditionCombo.SelectedItem as string;
                var selectedType = conditionCombo.FilterTypeList.FirstOrDefault(x => x.Value.ToString() == selectedItem);
                item.SelectedCondition = selectedType;
                conditionCombo.FilterType = selectedType;
            };

            if (item.SelectedType != null && ConditionMap.TryGetValue(item.SelectedType.Value.ToString(), out var condItems))
            {
                conditionCombo.ItemsSource = condItems.Select(x => x.Value);
                conditionCombo.FilterTypeList = condItems.ToList();
            }
            group.Children.Add(typeCombo);
            group.Children.Add(conditionCombo);
            group.Children.Add(textEdit);
            return group;
        }
        public static BaseEdit CreateEditorByDbType(dynamic item, double editorHeight)
        {
            BaseEdit editor;
            string dbType = item.InputValue.Key?.ToString().ToLower() ?? "varchar";
            switch (dbType)
            {
                case "int":
                case "bigint":
                case "smallint":
                case "tinyint":
                case "decimal":
                case "numeric":
                case "float":
                case "double":
                    var numberEdit = new SpinEdit
                    {
                        Width = 180,
                        Height = editorHeight,
                        FontFamily = new FontFamily("Microsoft YaHei"),
                        EditValue = Convert.ToDecimal(item.InputValue.Value ?? 0),
                    };
                    numberEdit.EditValueChanged += (s, e) =>
                    {
                        item.InputValue.Value = numberEdit.Value;
                    };
                    editor = numberEdit;
                    break;

                case "datetime":
                case "date":
                case "smalldatetime":
                    var dateEdit = new DateEdit
                    {
                        Width = 180,
                        Height = editorHeight,
                        FontFamily = new FontFamily("Microsoft YaHei"),
                        EditValue = item.InputValue.Value is DateTime dt ? dt : null,
                        NullText = "请选择日期"
                    };
                    dateEdit.EditValueChanged += (s, e) =>
                    {
                        item.InputValue.Value = dateEdit.EditValue;
                    };
                    editor = dateEdit;
                    break;

                case "bit":
                case "boolean":
                    var checkEdit = new CheckEdit
                    {
                        Width = 180,
                        Height = editorHeight,
                        FontFamily = new FontFamily("Microsoft YaHei"),
                        EditValue = Convert.ToBoolean(item.InputValue.Value ?? false),
                        Content = "是/否"
                    };
                    checkEdit.EditValueChanged += (s, e) =>
                    {
                        item.InputValue.Value = checkEdit.IsChecked;
                    };
                    editor = checkEdit;
                    break;

                default:
                    var textEdit = new TextEdit
                    {
                        Width = 180,
                        Height = editorHeight,
                        Text = item.InputValue.Value?.ToString(),
                        FontFamily = new FontFamily("Microsoft YaHei"),
                        NullText = "请输入关键字后回车查询"
                    };
                    textEdit.EditValueChanged += (s, e) =>
                    {
                        item.InputValue.Value = textEdit.Text;
                    };
                    editor = textEdit;
                    break;
            }
            return editor;
        }

        private static SearchEditItemViewModel CloneItem(SearchEditItemViewModel item)
        {
            return new SearchEditItemViewModel
            {
                SelectedType = item.SelectedType,
                SelectedCondition = item.SelectedCondition,
                InputValue = item.InputValue
            };
        }
    }

    public class SearchEditItemViewModel
    {
        public SearchEditOption SelectedType { get; set; }
        public SearchEditOption SelectedCondition { get; set; }
        public SearchEditOption InputValue { get; set; }
        public SearchEditItemViewModel() { }
        public SearchEditItemViewModel(SearchEditOption selectedType, SearchEditOption selectedCondition, SearchEditOption inputValue)
        {
            SelectedType = selectedType; SelectedCondition = selectedCondition; InputValue = inputValue;
        }
    }
    public class SearchEditOption
    {
        public string Key { get; set; }
        public object Value { get; set; }
        public SearchEditOption(string key, object value)
        {
            Key = key;
            Value = value;
        }
        public static SearchEditOption Create<T>(string key, T value) => new(key, value!);
    }

}
