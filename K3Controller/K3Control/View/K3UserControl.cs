using DevExpress.Xpf.Editors;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Helper;
using DiyDevExpress.Xpf.BarisControl.K3Controller.Model;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using UserControl = System.Windows.Controls.UserControl;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.View
{
    public class K3UserControl : UserControl
    {
        public Func<string, ILoadingWait> Wait { get; set; }
        public Func<object, Task<bool>> AddXtraFormPage { get; set; }
        public Dictionary<string, object> Parameters { get; set; }
        public K3UserControl()
        {
            this.IsVisibleChanged += MyWpfControl_IsVisibleChanged;
        }

        public bool TryGetModel<T>(out T model) where T : class
        {
            if (DataContext is K3ViewModel viewModel && viewModel.Data is T _model)
            {
                model = _model;
                return true;
            }
            model = default;
            return false;
        }

        public void RefreshDataContext()
        {
            var old = DataContext;
            DataContext = null;
            DataContext = old;
        }
        private bool _hasFocused = false;
        private void MyWpfControl_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (IsVisible && !_hasFocused)
            {
                _hasFocused = true;
                Dispatcher.BeginInvoke(new Action(() =>
                {
                    var edit = FindFirstTextEdit(this);
                    if (edit != null)
                    {
                        edit.Focus();
                        Keyboard.Focus(edit);
                        edit.SelectAll();
                    }
                }), DispatcherPriority.ApplicationIdle);
            }
        }
        public static TextEdit FindFirstTextEdit(DependencyObject parent)
        {
            if (parent == null) return null;
            if (parent is TextEdit edit && edit.IsEnabled && edit.Visibility == Visibility.Visible && edit.IsTabStop) return edit;
            int count = VisualTreeHelper.GetChildrenCount(parent);
            for (int i = 0; i < count; i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                var result = FindFirstTextEdit(child);
                if (result != null) return result;
            }
            if (parent is ContentControl cc && cc.Content is DependencyObject content)
            {
                var result = FindFirstTextEdit(content);
                if (result != null) return result;
            }
            if (parent is Decorator decorator && decorator.Child != null)
            {
                var result = FindFirstTextEdit(decorator.Child);
                if (result != null) return result;
            }
            return null;
        }
    }
}
