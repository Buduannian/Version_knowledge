using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Excel_Instance = Microsoft.Office.Interop.Excel;
namespace JGVision.文件输出类
{
    /// <summary>
    /// 操作excel 工具包下载Microsoft.Office.Interop.Excel库
    /// </summary>
    public class Excel
    {
        Excel_Instance.Application excelApp = null;//工作薄应用实例
        Excel_Instance.Workbook workbook = null;//工作薄
        Excel_Instance.Worksheet worksheet = null;//工作表
        public Excel() 
        {
            excelApp = new Excel_Instance.Application();
            workbook = excelApp.Workbooks.Add();
            worksheet= workbook.Worksheets.Add();
            excelApp.Visible = false; // 后台运行
            excelApp.DisplayAlerts = false; // 不显示警告提示

        }
        public void WriteDataToExcel( string filePath,string[]title,List<string[]>dates,int font=16, string sheet_name="sheet1")
        {
            try
            {
                worksheet.Name =sheet_name;

                // ================== 写入数据的各种方法 ==================
                string[] tites_rang = { "A", "B", "C", "D", "E", "F", "G", "H", "H", "I", "K","L","M","N","O","P","Q","R","S","T","U","V","W","X","Y","Z" };
                // 方法2：使用Range写入多个单元格
                dates.Insert(0, title);
                worksheet.Range[title[0], title[title.Length - 1]].Value = dates.ToArray();
                worksheet.Range[title[0], title[title.Length - 1]].Font.Bold = true;
                worksheet.Range[title[0], title[title.Length - 1]].Font.Size = font;
                worksheet.Range[title[0], title[title.Length - 1]].Borders.LineStyle = Excel_Instance.XlLineStyle.xlContinuous;
                worksheet.Range[title[0], title[title.Length - 1]].Borders.Weight = Excel_Instance.XlBorderWeight.xlThin;
                worksheet.Range[title[0], title[title.Length - 1]].Interior.Color = Excel_Instance.XlRgbColor.rgbBlack;
                // 自动调整列宽
                worksheet.Columns.AutoFit();           
                // 保存工作簿
                workbook.SaveAs(filePath, Excel_Instance.XlFileFormat.xlOpenXMLWorkbook);

            }
            catch (Exception ex)
            {
                
            }
            finally
            {
                // 清理资源
                if (workbook != null)
                {
                    workbook.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                }

                if (excelApp != null)
                {
                    excelApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
                }

                if (worksheet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
        public void WriteImageToExcel(string filepath,object image)
        {

        }
        /// <summary>
        /// 从Excel表格读取数据
        /// </summary>
        /// <param name="filePath">文件路径</param>
        /// <param name="readmode">读取模式</param>
        /// <param name="row">表格行</param>
        /// <param name="col">表格列</param>
        /// <param name="column_name">表格列名</param>
        /// <param name="rang">表格范围</param>
        /// <returns></returns>
        public dynamic ReadExcelData(string filePath,ReadMode readmode,int row=0,int col=0,string column_name="",params string[]rang)
        {
            Excel_Instance.Range range = null;
            dynamic date = null;
            try
            {           
                // 打开工作簿
                workbook = excelApp.Workbooks.Open(filePath);

                // 获取第一个工作表
                worksheet = (Excel_Instance.Worksheet)workbook.Sheets[1];

                // 获取已使用数据范围
                range = worksheet.UsedRange;

                // ================== 读取数据的各种方法 ==================
             
                switch(readmode)
                {
                    case ReadMode.读取整个工作表到二维数组:
                        object[,] dataArray = (object[,])range.Value;
                        date = dataArray;
                        break;
                    case ReadMode.读取特定范围:
                        Excel_Instance.Range dataRange = worksheet.Range[rang[0],rang[rang.Length-1]];
                        object[,] rangeData = (object[,])dataRange.Value;
                        date = dataRange;
                        break;
                    case ReadMode.读取特定列:
                        List<string> column_value = ReadColumn(worksheet,col); 
                        date = column_value;
                        break;
                    case ReadMode.读取特定单元格:
                        var value= ((Excel_Instance.Range)worksheet.Cells[row,col]).Value;
                        date = value;
                        break;
                    case ReadMode.查找特定值:
                        List<CellPosition> foundCells = FindCells(worksheet, column_name);
                        break;
                    case ReadMode.读取数据到DataTable:
                        DataTable dataTable = ReadRangeToDataTable(range);
                        date= dataTable;
                        break;
                    case ReadMode.读取整行:
                        Excel_Instance.Range rowRange = (Excel_Instance.Range)worksheet.Rows[row];
                        object[,] rowData = (object[,])rowRange.Value;
                        date = rowData;
                        break;
                }
               
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取 Excel 时出错: {ex.Message}");
            }
            finally
            {
                // 清理资源
                if (range != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(range);
                if (worksheet != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(worksheet);

                if (workbook != null)
                {
                    workbook.Close(false);
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(workbook);
                }

                if (excelApp != null)
                {
                    excelApp.Quit();
                    System.Runtime.InteropServices.Marshal.ReleaseComObject(excelApp);
                }

                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
            return date;
        }

        // 辅助方法：将Excel范围读取到DataTable
        private DataTable ReadRangeToDataTable(Excel_Instance.Range range)
        {
            DataTable table = new DataTable();

            // 添加列
            int columnCount = range.Columns.Count;
            for (int col = 1; col <= columnCount; col++)
            {
                table.Columns.Add($"Column{col}");
            }

            // 添加行数据
            object[,] values = (object[,])range.Value;
            int rowCount = values.GetLength(0);

            for (int row = 1; row <= rowCount; row++)
            {
                DataRow dataRow = table.NewRow();
                for (int col = 1; col <= columnCount; col++)
                {
                    dataRow[col - 1] = values[row, col]?.ToString() ?? DBNull.Value.ToString();
                }
                table.Rows.Add(dataRow);
            }

            return table;
        }

        // 辅助方法：读取整列
        private List<string> ReadColumn(Excel_Instance.Worksheet worksheet, int column)
        {
            List<string> columnData = new List<string>();
            Excel_Instance.Range usedRange = worksheet.UsedRange;
            int rowCount = usedRange.Rows.Count;

            for (int row = 1; row <= rowCount; row++)
            {
                Excel_Instance.Range cell = (Excel_Instance.Range)worksheet.Cells[row, column];
                if (cell.Value != null)
                {
                    columnData.Add(cell.Value.ToString());
                }
                else
                {
                    columnData.Add(string.Empty);
                }
                System.Runtime.InteropServices.Marshal.ReleaseComObject(cell);
            }

            return columnData;
        }

        // 辅助方法：查找包含特定文本的单元格
        private List<CellPosition> FindCells(Excel_Instance.Worksheet worksheet, string searchText)
        {
            List<CellPosition> positions = new List<CellPosition>();
            Excel_Instance.Range usedRange = worksheet.UsedRange;
            Excel_Instance.Range found = null;

            try
            {
                // 查找第一个匹配项
                found = usedRange.Find(
                    What: searchText,
                    LookIn: Excel_Instance.XlFindLookIn.xlValues,
                    LookAt: Excel_Instance.XlLookAt.xlPart,
                    SearchOrder: Excel_Instance.XlSearchOrder.xlByRows
                );

                if (found != null)
                {
                    string firstAddress = found.Address;

                    do
                    {
                        positions.Add(new CellPosition
                        {
                            Row = found.Row,
                            Column = found.Column,
                            Value = found.Value?.ToString()
                        });

                        // 查找下一个匹配项
                        found = usedRange.FindNext(found);

                    } while (found != null && found.Address != firstAddress);
                }
            }
            finally
            {
                if (found != null) System.Runtime.InteropServices.Marshal.ReleaseComObject(found);
            }

            return positions;
        }
    }
    // 单元格位置信息类
    public class CellPosition
    {
        public int Row { get; set; }
        public int Column { get; set; }
        public string Value { get; set; }
    }
    public enum ReadMode
    {
        读取整个工作表到二维数组,
        读取特定单元格,
        读取特定范围,
        读取整行,
        读取数据到DataTable,
        读取特定列,
        查找特定值,

    }
}
