using DevExpress.Utils;
using DevExpress.Xpf.Charts;
using DevExpress.Xpf.Core;
using DevExpress.Xpf.Grid;
using DevExpress.XtraPrinting;
using DiyDevExpress.Xpf.BarisControl.Helper;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Input;
using System.Windows.Shapes;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public static class K3Command
    {
        public static ICommand Message(string message)
        {
            return new DevExpress.Mvvm.DelegateCommand(() =>
            ThemedMessageBox.Show("消息提示", message, MessageBoxButton.OK));
        }
        public static ICommand Command(Action command) { return new DevExpress.Mvvm.DelegateCommand(() => { command?.Invoke(); }); }
        public static ICommand Command(Action<object> command) { return new DevExpress.Mvvm.DelegateCommand<object>((parameter) => { command?.Invoke(parameter); }); }

        public static ICommand CommandAsync(Func<Task> asyncCommand)
        {
            return new DevExpress.Mvvm.DelegateCommand(async () =>
            {
                if (asyncCommand != null) await asyncCommand();
            });
        }
        public static ICommand ParamCommand<T>(Action<T> command) { return new DevExpress.Mvvm.DelegateCommand<T>(param => { command?.Invoke(param); }); }
        public static ICommand ParamCommandAsync<T>(Func<T, Task> asyncCommand)
        {
            return new DevExpress.Mvvm.DelegateCommand<T>(async param =>
            {
                if (asyncCommand != null) await asyncCommand(param);
            });
        }
        public static ICommand Import(Func<DataTable, Task> callback)
        {
            return new DevExpress.Mvvm.DelegateCommand(async () =>
            {
                var dialog = new OpenFileDialog
                {
                    Title = "请选择要读取的 Excel 文件",
                    Filter = "Excel 文件 (*.xlsx)|*.xlsx|所有文件 (*.*)|*.*",
                    RestoreDirectory = true,
                    Multiselect = false
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var dt = ExcelImporterHelper.ImportExcelToDataTable(dialog.FileName, 0, false, true);
                        if (callback != null) await callback(dt);
                    }
                    catch (Exception ex)
                    {
                        ThemedMessageBox.Show($"导入失败：{ex.Message}");
                    }
                }
            });
        }
        public static ICommand Export(GridControl grid, string defaultTitle, bool ShowBandHeaders = false)
        {
            return new DevExpress.Mvvm.DelegateCommand(() =>
            {
                if (grid?.View == null) return;
                var dialog = new SaveFileDialog
                {
                    Title = "请选择导出路径",
                    FileName = $"{defaultTitle}-{DateTime.Now:yyyy-MM-dd}.xlsx",
                    Filter = "Excel 文件 (*.xlsx)|*.xlsx",
                    DefaultExt = ".xlsx"
                };
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    var view = (TableView)grid.View;
                    view.ExportToXlsx(dialog.FileName, new XlsxExportOptionsEx
                    {
                        TextExportMode = TextExportMode.Value,
                        ShowBandHeaders = ShowBandHeaders ? DefaultBoolean.True : DefaultBoolean.False,
                        AllowSortingAndFiltering = DefaultBoolean.False,
                    });
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
                    ThemedMessageBox.Show($"导出成功！文件路径：{dialog.FileName}");
                }
            });
        }
        public static ICommand ExportFromStream(Func<Task<Stream>> getStream, string defaultTitle)
        {
            return new DevExpress.Mvvm.DelegateCommand(async () =>
            {
                var dialog = new SaveFileDialog
                {
                    Title = "请选择导出路径",
                    FileName = $"{defaultTitle}-{DateTime.Now:yyyy-MM-dd}.xlsx",
                    Filter = "Excel 文件 (*.xlsx)|*.xlsx",
                    DefaultExt = ".xlsx"
                };
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    using var stream = await getStream() ?? throw new Exception("未获取到文件流");
                    using (var fileStream = new FileStream(dialog.FileName, FileMode.Create, FileAccess.Write, FileShare.None))
                    {
                        await stream.CopyToAsync(fileStream);
                    }
                    Process.Start(new ProcessStartInfo(dialog.FileName) { UseShellExecute = true });
                    ThemedMessageBox.Show($"导出成功！文件路径：{dialog.FileName}");
                }
                catch (Exception ex)
                {
                    if (ex.Message.Contains("used by another process")) { ThemedMessageBox.Show($"导出失败：当前同名文件被其他程序占用！"); return; }
                    ThemedMessageBox.Show($"导出失败：{ex.Message}");
                }
            });
        }
    }
}
