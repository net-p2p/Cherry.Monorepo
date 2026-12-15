using DevExpress.Utils;
using DevExpress.Xpf.Accordion;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.LayoutControl;
using DevExpress.Xpf.NavBar;
using DevExpress.XtraBars.Navigation;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.HomeControl.CardControl;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.View;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Model;
using DiyDevExpress.Xpf.BarisControl.Models.Xmaker.Account.PermissionModel;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static DevExpress.Utils.Drawing.Helpers.NativeMethods;
using AccordionControl = DevExpress.Xpf.Accordion.AccordionControl;
using Application = System.Windows.Application;
using Binding = System.Windows.Data.Binding;
using Button = System.Windows.Controls.Button;
using Color = System.Windows.Media.Color;
using ColorConverter = System.Windows.Media.ColorConverter;
using FontFamily = System.Windows.Media.FontFamily;
using UserControl = System.Windows.Controls.UserControl;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.MenuDetailControl
{
    public partial class MenuDetailControl : UserControl
    {
        public MenuDetailControl()
        {
            InitializeComponent();
            this.DataContextChanged += MenuDetailControl_DataContextChanged;
        }
        private void MenuDetailControl_DataContextChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (sender is not MenuDetailControl control) return;
            if (control.FindName("LayoutContainer") is not LayoutGroup verticalGroup) return;
            if (e.NewValue is K3ViewModel view && view.Data is K3MenuViewModel empty)
            {
                verticalGroup.Children.Clear();
                var contentGroup = new LayoutGroup { Padding = new Thickness(0), Margin = new Thickness(0) };
                contentGroup.Children.Add(new ContentPresenter { Content = CreateAccordion(empty) });
                verticalGroup.Children.Add(contentGroup);
            }
        }

        private static ScrollViewer CreateAccordion(K3MenuViewModel empty)
        {
            Dictionary<string, WrapPanel> stackPanelDictionary = new();
            List<StackPanel> accordions = new();
            if (empty.Permission is null) { return new ScrollViewer(); }
            foreach (var item in empty.Permission)
            {
                if (item.PerType is Entitys.PerType.Folder)
                {
                    var stackPanel = new StackPanel();
                    var headerGrid = new Grid { Margin = new Thickness(0, 0, 0, 16) };
                    var titleText = new TextBlock
                    {
                        Text = item.PerName,
                        FontSize = 18,
                        FontWeight = FontWeights.SemiBold,
                        Foreground = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#333333")),
                        FontFamily = new FontFamily("Microsoft YaHei"),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Center
                    };
                    headerGrid.Children.Add(titleText);
                    var divider = new Border
                    {
                        Height = 1,
                        Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E8E8E8")),
                        Margin = new Thickness(0, 0, 0, 0),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Stretch
                    };
                    var wrapPanel = new WrapPanel
                    {
                        Orientation = System.Windows.Controls.Orientation.Horizontal,
                        Margin = new Thickness(15, 10, 15, 10),
                        HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                        VerticalAlignment = VerticalAlignment.Top
                    };
                    stackPanel.Children.Add(headerGrid);
                    stackPanel.Children.Add(divider);
                    stackPanelDictionary[item.Id] = wrapPanel;
                    stackPanel.Children.Add(wrapPanel);
                    accordions.Add(stackPanel);
                }
                if (item.PerType is Entitys.PerType.Form or Entitys.PerType.Link)
                {
                    if (stackPanelDictionary.TryGetValue(item.ParentId, out var existingStackPanel))
                    {
                        string Lable = string.IsNullOrWhiteSpace(item.MethodName) ? item.PerName : $"{item.PerName}-{item.MethodName}";
                        var StackPanelButton = new StackPanel
                        {
                            Orientation = System.Windows.Controls.Orientation.Horizontal
                        };
                        var button = CreateLinkButton();
                        button.Content = Lable;
                        button.Margin = new Thickness(0, 0, 0, 10);
                        button.MouseEnter += (s, e) =>
                        {
                            button.Foreground = System.Windows.Media.Brushes.Blue;
                            button.Background = System.Windows.Media.Brushes.Transparent;
                            button.SetValue(TextBlock.TextDecorationsProperty, TextDecorations.Underline);
                        };
                        button.MouseLeave += (s, e) =>
                        {
                            button.Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#666666");
                            button.Background = System.Windows.Media.Brushes.Transparent;
                            button.SetValue(TextBlock.TextDecorationsProperty, null);
                        };
                        button.Click += (s, e) => empty.ClickCommand?.Execute(item);
                        StackPanelButton.Children.Add(button);
                       
                        var StarBtn = new SimpleButton
                        {
                            Background = System.Windows.Media.Brushes.Transparent,
                            BorderThickness = new Thickness(0),
                            HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                            Margin = new Thickness(3, 0, 100, 10)
                        };    
                        var source = (ImageSource)Application.Current.Resources["KdIcon"];
                        var IsStart = empty.StarList?.Contains(item.Id) ?? false;
                        StarBtn.Glyph = new CroppedBitmap((BitmapSource)source, IsStart ? new Int32Rect(78, 1525, 15, 15) : new Int32Rect(0, 1525, 15, 15));
                        StarBtn.MouseEnter += (s, e) => StarBtn.Glyph = new CroppedBitmap((BitmapSource)source, IsStart ? new Int32Rect(78, 1525, 15, 15) : new Int32Rect(81, 1631, 15, 15));
                        StarBtn.MouseLeave += (s, e) => StarBtn.Glyph = new CroppedBitmap((BitmapSource)source, IsStart ? new Int32Rect(78, 1525, 15, 15) : new Int32Rect(0, 1525, 15, 15));
                        StarBtn.Click += (s, e) =>
                        {
                            IsStart = !IsStart;
                            StarBtn.Glyph = new CroppedBitmap((BitmapSource)source, IsStart ? new Int32Rect(78, 1525, 15, 15) : new Int32Rect(81, 1631, 15, 15));
                            empty.StarCommand?.Execute(item);
                        };      
                        StackPanelButton.Children.Add(StarBtn);
                        existingStackPanel.Children.Add(StackPanelButton);
                    }
                }
            }
            var scrollViewer = new ScrollViewer
            {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Padding = new Thickness(15)
            };
            var StackPanelGroup = new StackPanel();
            foreach (var item in accordions)
            {
                StackPanelGroup.Children.Add(item);
            }
            scrollViewer.Content = StackPanelGroup;
            return scrollViewer;
        }
        private static SimpleButton CreateLinkButton()
        {
            var simpleTemplate = new ControlTemplate(typeof(Button));
            var borderFactory = new FrameworkElementFactory(typeof(Border));
            borderFactory.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(Button.BackgroundProperty));
            borderFactory.SetValue(Border.BorderBrushProperty, new TemplateBindingExtension(Button.BorderBrushProperty));
            borderFactory.SetValue(Border.BorderThicknessProperty, new TemplateBindingExtension(Button.BorderThicknessProperty));
            borderFactory.SetValue(Border.CornerRadiusProperty, new Binding("CornerRadius") { RelativeSource = RelativeSource.TemplatedParent });
            var contentFactory = new FrameworkElementFactory(typeof(ContentPresenter));
            contentFactory.SetValue(ContentPresenter.HorizontalAlignmentProperty, System.Windows.HorizontalAlignment.Center);
            contentFactory.SetValue(ContentPresenter.VerticalAlignmentProperty, VerticalAlignment.Center);
            borderFactory.AppendChild(contentFactory);
            simpleTemplate.VisualTree = borderFactory;
            SimpleButton button = new()
            {
                Background = System.Windows.Media.Brushes.Transparent,
                BorderThickness = new Thickness(0),
                Foreground = (System.Windows.Media.Brush)new System.Windows.Media.BrushConverter().ConvertFromString("#666666"),
                Cursor = System.Windows.Input.Cursors.Hand,
                FontFamily = new FontFamily("Microsoft YaHei"),
                Padding = new Thickness(2),
                HorizontalAlignment = System.Windows.HorizontalAlignment.Left,
                FontSize = 14,
                Template = simpleTemplate
            };
            return button;
        }
    }
}
