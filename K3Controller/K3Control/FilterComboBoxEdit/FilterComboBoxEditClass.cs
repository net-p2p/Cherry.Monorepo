using DevExpress.Xpf.Editors;
using DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.SearchEditControl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.FilterComboBoxEdit
{
    public class FilterComboBoxEdit : ComboBoxEdit
    {
        public static readonly DependencyProperty FilterTypeProperty =
            DependencyProperty.Register(
                nameof(FilterType),
                typeof(SearchEditOption),
                typeof(FilterComboBoxEdit),
                new PropertyMetadata(null)
            );

        public SearchEditOption FilterType
        {
            get => (SearchEditOption)GetValue(FilterTypeProperty);
            set => SetValue(FilterTypeProperty, value);
        }
        public static readonly DependencyProperty FilterTypeListProperty =
            DependencyProperty.Register(
                nameof(FilterTypeList),
                typeof(List<SearchEditOption>),
                typeof(FilterComboBoxEdit),
                new PropertyMetadata(null)
            );
        public List<SearchEditOption> FilterTypeList
        {
            get => (List<SearchEditOption>)GetValue(FilterTypeListProperty);
            set => SetValue(FilterTypeListProperty, value);
        }
    }
}
