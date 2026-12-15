using DevExpress.Export.Xl;
using DevExpress.SpreadsheetSource;
using System.Data;
using System.IO;

namespace DiyDevExpress.Xpf.BarisControl.K3Controller.Helper
{
    public class ExcelImporterHelper
    {
        /// <summary>
        /// 从Excel文件导入数据到DataTable
        /// </summary>
        /// <param name="filePath">Excel文件路径</param>
        /// <param name="sheetIndex">工作表索引（默认为0），0表示第一个工作表</param>
        /// <param name="firstRowTitle">过滤首行标题（默认为true），Excel首行可能是表名或标题行时需要过滤掉</param>
        /// <param name="firstRowColumnName">是否包含列名（默认为true），excel有列名设置true，excel无列名设置false</param>
        /// <returns>包含Excel数据的DataTable</returns>
        public static DataTable ImportExcelToDataTable(string filePath, int sheetIndex = 0, bool firstRowTitle = true, bool firstRowColumnName = true)
        {
            // 参数校验
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("文件路径不能为空");

            if (!File.Exists(filePath))
                throw new FileNotFoundException("文件不存在", filePath);

            string extension = Path.GetExtension(filePath).ToLower();

            if (extension is not (".xlsx" or ".xls"))
                throw new NotSupportedException("不支持的文件格式，仅支持.xls和.xlsx");

            using ISpreadsheetSource spreadsheetSource = SpreadsheetSourceFactory.CreateSource(filePath);
            IWorksheet worksheet = spreadsheetSource.Worksheets[sheetIndex] ?? throw new ArgumentException($"工作表索引 {sheetIndex} 无效");
            ISpreadsheetDataReader dataReader = spreadsheetSource.GetDataReader(worksheet);

            int rowCount = 0;
            DataTable dataTable = new();
            while (dataReader.Read())
            {
                if (rowCount++ is 0 && firstRowTitle) continue;
                if (dataTable.Columns.Count == 0)
                {
                    for (int i = 0; i < dataReader.FieldsCount; i++)
                    {
                        XlVariantValue cellValue = dataReader.GetValue(i);

                        string columnName = firstRowColumnName && cellValue != null ? cellValue.TextValue : $"Column_{i}";

                        // 处理重复列名
                        string uniqueName = columnName;
                        int counter = 1;
                        while (dataTable.Columns.Contains(uniqueName))
                        {
                            uniqueName = $"{columnName}_{counter++}";
                        }

                        dataTable.Columns.Add(uniqueName, typeof(string));
                    }
                    if (firstRowColumnName) continue;
                }

                var row = dataTable.NewRow();
                bool hasData = false;
                for (int i = 0; i < dataReader.FieldsCount; i++)
                {
                    if (i > dataTable.Columns.Count - 1)
                        break;
                    //throw new ArgumentException($"数据行 {rowCount} 的列数 ({i + 1}) 超过了标题行或第一行数据定义的列数 ({dataTable.Columns.Count})。");

                    XlVariantValue cell = dataReader.GetValue(i);
                    string cellValue = GetCellValueAsString(cell);

                    if (!string.IsNullOrEmpty(cellValue)) hasData = true;
                    row[i] = cellValue;
                }
                // 仅添加包含数据的行
                if (hasData) dataTable.Rows.Add(row);
            }
            return dataTable;
        }

        /// <summary>
        /// 获取单元格的字符串值
        /// </summary>
        private static string GetCellValueAsString(XlVariantValue cell)
        {
            if (cell == null) return string.Empty;
            return cell.Type switch
            {
                XlVariantValueType.Boolean => cell.BooleanValue.ToString(),
                XlVariantValueType.Numeric => cell.NumericValue.ToString(),
                XlVariantValueType.Text => cell.TextValue.ToString(),
                XlVariantValueType.DateTime => cell.DateTimeValue.ToString("yyyy-MM-dd HH:mm:ss"),
                XlVariantValueType.Error => cell.ErrorValue.ToString(),
                _ => string.Empty,
            };
        }


    }
}
