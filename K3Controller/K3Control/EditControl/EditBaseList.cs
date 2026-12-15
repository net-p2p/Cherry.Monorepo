using DevExpress.Xpf.LayoutControl;
using System.Windows;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.EditControl
{
    public static class EditBaseList
    {
        public static Dictionary<string, EditList> BaseList { get; set; } = new Dictionary<string, EditList>
        {
            ["FBillNo"] = new() { Label = "单据编号", BindingPath = "FBillNo", Type = EditType.Text },
            ["FBillType"] = new() { Label = "单据类型", BindingPath = "FBillType", Type = EditType.ComboBox },
            ["FDate"] = new() { Label = "单据日期", BindingPath = "FDate", Type = EditType.Date },
            ["RowBreak1"] = new() { Type = EditType.RowBreak },
            ["FDocumentStatus"] = new() { Label = "单据状态", BindingPath = "FDocumentStatus", Type = EditType.ComboBox },
            ["FCreateOrgId"] = new() { Label = "使用组织", BindingPath = "FCreateOrgId", Type = EditType.ComboBox, ItemsSource = new[] { "是", "否" } },
            ["FDescription"] = new() { Label = "备注", BindingPath = "FDescription", Type = EditType.Memo }
        };
        public static Dictionary<string, EditList> OtherList { get; set; } = new Dictionary<string, EditList>
        {
            ["FCreatorId"] = new() { Label = "创建人", BindingPath = "FCreatorId", Type = EditType.Text, IsEnabled = false },
            ["FApproverId"] = new() { Label = "审核人", BindingPath = "FApproverId", Type = EditType.Text, IsEnabled = false },
            ["FCanceler"] = new() { Label = "作废人", BindingPath = "FCanceler", Type = EditType.Text, IsEnabled = false },
            ["RowBreak1"] = new() { Type = EditType.RowBreak },
            ["FCreateDate"] = new() { Label = "创建日期", BindingPath = "FCreateDate", Type = EditType.Date, IsEnabled = false },
            ["FApproveDate"] = new() { Label = "审核日期", BindingPath = "FApproveDate", Type = EditType.Date, IsEnabled = false },
            ["FCancelDate"] = new() { Label = "作废日期", BindingPath = "FCancelDate", Type = EditType.Date, IsEnabled = false },
            ["RowBreak2"] = new() { Type = EditType.RowBreak },
            ["FModifierId"] = new() { Label = "修改人", BindingPath = "FModifierId", Type = EditType.Text, IsEnabled = false },
            ["FModifyDate"] = new() { Label = "修改日期", BindingPath = "FModifyDate", Type = EditType.Date, IsEnabled = false },
            ["FCancelStatus"] = new() { Label = "作废状态", BindingPath = "c", Type = EditType.ComboBox, IsEnabled = false },
        };
        public static EditList RowBreak()
        {
            return new() { Type = EditType.RowBreak };
        }
    }
}
