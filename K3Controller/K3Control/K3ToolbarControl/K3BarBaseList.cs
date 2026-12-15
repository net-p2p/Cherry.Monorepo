using DiyDevExpress.Xpf.BarisControl.K3Controller.Helper;
using System.ComponentModel.Design;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.K3Control.K3ToolbarControl
{
    public static class K3BarBaseList
    {
        public static Dictionary<string, K3BarItem> TabsTop { get; set; } = new()
        {
            ["Modify"] = new() { ItemType = BarItemType.Button, Content = "修改" },
            ["Sep1"] = new() { ItemType = BarItemType.Separator },
            ["Add"] = new() { ItemType = BarItemType.SplitButton, Content = "新增", Children = new Dictionary<string, K3BarItem> { ["AddNew"] = new() { Content = "新增" }, ["Copy"] = new() { Content = "复制" } } },
            ["Save"] = new() { ItemType = BarItemType.SplitButton, Content = "保存", Children = new Dictionary<string, K3BarItem> { ["Save"] = new() { Content = "保存" }, ["Temp"] = new() { Content = "暂存" } } },
            ["Submit"] = new() { ItemType = BarItemType.SplitButton, Content = "提交",Children = new Dictionary<string, K3BarItem> { ["Submit"] = new() { Content = "提交" }, ["Undo"] = new() { Content = "撤销" } } },
            ["Approve"] = new() { ItemType = BarItemType.SplitButton, Content = "审核",Children = new Dictionary<string, K3BarItem> { ["Approve"] = new() { Content = "审核" }, ["Reverse"] = new() { Content = "反审核" } } },
            ["Sep2"] = new() { ItemType = BarItemType.Separator },
            ["Select"] = new() { ItemType = BarItemType.Button, Content = "选单" },
            ["PushDown"] = new() { ItemType = BarItemType.Button, Content = "下推" },
            ["Query"] = new() { ItemType = BarItemType.SubItem, Content = "关联查询", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["BizOps"] = new() { ItemType = BarItemType.SubItem, Content = "业务操作", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["List"] = new() { ItemType = BarItemType.Button, Content = "列表" },
            ["Options"] = new() { ItemType = BarItemType.SubItem, Content = "选项", Children = new Dictionary<string, K3BarItem> { ["Setting"] = new() { Content = "选项" }, ["Export"] = new() { Content = "导出" } } },
            ["Sep3"] = new() { ItemType = BarItemType.Separator },
            ["Exit"] = new() { ItemType = BarItemType.Button, Content = "退出" }
        };

        public static Dictionary<string, K3BarItem> TabsDetail { get; set; } = new()
        {
            ["AddRow"] = new() { ItemType = BarItemType.Button, Content = "新增行" },
            ["CopyRow"] = new() { ItemType = BarItemType.Button, Content = "复制行" },
            ["DeleteRow"] = new() { ItemType = BarItemType.Button, Content = "删除行" },
            ["BatchFill"] = new() { ItemType = BarItemType.Button, Content = "批量填充" },
            ["BizOps"] = new() { ItemType = BarItemType.SubItem, Content = "业务操作", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["BizQuery"] = new() { ItemType = BarItemType.SubItem, Content = "业务查询", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["RowExec"] = new() { ItemType = BarItemType.SubItem, Content = "行执行", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["Attachment"] = new() { ItemType = BarItemType.Button, Content = "附件" }
        };

        public static Dictionary<string, K3BarItem> Search { get; set; } = new()
        {
            ["Filter"] = new() { ItemType = BarItemType.Button, Content = "过滤" },
            ["Refresh"] = new() { ItemType = BarItemType.Button, Content = "刷新" },
            ["Sep1"] = new() { ItemType = BarItemType.Separator },
            ["Add"] = new() { ItemType = BarItemType.SplitButton, Content = "新增", Children = new Dictionary<string, K3BarItem> { ["AddNew"] = new() { Content = "新增" }, ["Copy"] = new() { Content = "复制" } } },
            ["Delete"] = new() { ItemType = BarItemType.Button, Content = "删除" },
            ["Submit"] = new() { ItemType = BarItemType.SplitButton, Content = "提交", Children = new Dictionary<string, K3BarItem> { ["Submit"] = new() { Content = "提交" }, ["Undo"] = new() { Content = "撤销" } } },
            ["Approve"] = new() { ItemType = BarItemType.SplitButton, Content = "审核", Children = new Dictionary<string, K3BarItem> { ["Approve"] = new() { Content = "审核" }, ["Reverse"] = new() { Content = "反审核" } } },
            ["Sep2"] = new() { ItemType = BarItemType.Separator },
            ["PushDown"] = new() { ItemType = BarItemType.Button, Content = "下推" },
            ["Query"] = new() { ItemType = BarItemType.SubItem, Content = "关联查询", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["BizOps"] = new() { ItemType = BarItemType.SubItem, Content = "业务操作", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "选项" }, ["Op2"] = new() { Content = "导出"} } },
            ["BizQuery"] = new() { ItemType = BarItemType.SubItem, Content = "业务查询", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["Sep3"] = new() { ItemType = BarItemType.Separator },
            ["RowExec"] = new() { ItemType = BarItemType.SubItem, Content = "行执行", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "操作1" }, ["Op2"] = new() { Content = "操作2" } } },
            ["LightAnalysis"] = new() { ItemType = BarItemType.Button, Content = "轻分析" },
            ["Options"] = new() { ItemType = BarItemType.SubItem, Content = "选项", Children = new Dictionary<string, K3BarItem> { ["Op1"] = new() { Content = "选项" }, ["Export"] = new() { Content = "导出" } } },
            ["Modify"] = new() { ItemType = BarItemType.Button, Content = "修改" },
            ["Exit"] = new() { ItemType = BarItemType.Button, Content = "退出" }
        };
    }
}
