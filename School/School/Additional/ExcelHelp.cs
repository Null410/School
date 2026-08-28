//ExcelHelp.cs
using Microsoft.Office.Interop.Excel;
using System;

namespace School
{
    class ExcelHelp
    {
        public static bool ExportPupilEstimates(System.Data.DataTable tbl, string filePath,
            string pupilName, string pupilClass, string year)
        {
            var excelApp = new Application();
            excelApp.Workbooks.Add();
            _Worksheet workSheet = excelApp.ActiveSheet;
            workSheet.Name = "Оценки ученика";
            int x = 5, y = 1;
            ExportDataTable(workSheet, tbl, x, y);
            // Форматирование
            FormatWorksheet(workSheet, x, y, tbl.Rows.Count, tbl.Columns.Count);
            // Данные ученика
            x = 1; y = 1;
            workSheet.Cells[x, y] = "Учебный год:";
            workSheet.Cells[x++, y + 1] = year;
            workSheet.Cells[x, y] = "Класс:";
            workSheet.Cells[x++, y + 1] = pupilClass;
            workSheet.Cells[x, y] = "ФИО ученика:";
            workSheet.Cells[x++, y + 1] = pupilName;
            try
            {
                workSheet.SaveAs(filePath);
            }
            catch (Exception)
            {
                excelApp.Quit();
                return false;
            }
            excelApp.Quit();
            return true;
        }
        public static bool ExportBestPupils(System.Data.DataTable tbl, string filePath,
            string year)
        {
            int pupilsCount = tbl.Rows.Count;
            var excelApp = new Application();
            excelApp.Workbooks.Add();
            _Worksheet workSheet = excelApp.ActiveSheet;
            workSheet.Name = "Отличившиеся в обучении";
            int x = 1, y = 1;
            workSheet.Cells[x, y] = "Учебный год:";
            workSheet.Cells[x++, y + 1] = year;
            workSheet.Cells[x, y] = "Число отличников:";
            workSheet.Cells[x++, y + 1] = pupilsCount;
            ++x;
            ExportDataTable(workSheet, tbl, x, y);
            FormatWorksheet(workSheet, x, y, tbl.Rows.Count, tbl.Columns.Count);
            try
            {
                workSheet.SaveAs(filePath);
            }
            catch (Exception)
            {
                excelApp.Quit();
                return false;
            }
            excelApp.Quit();
            return true;
        }
        static void ExportDataTable(_Worksheet workSheet, System.Data.DataTable tbl,
            int x = 1, int y = 1)
        {
            // Экспорт заголовков
            for (var i = 0; i < tbl.Columns.Count; i++)
            {
                workSheet.Cells[x, i + y] = tbl.Columns[i].ColumnName;
            }
            // Экспорт данных
            for (var i = 0; i < tbl.Rows.Count; i++)
            {
                for (var j = 0; j < tbl.Columns.Count; j++)
                {
                    workSheet.Cells[x + i + 1, j + 1] = tbl.Rows[i][j];
                }
            }
        }
        static void FormatWorksheet(_Worksheet workSheet, int x, int y, int rowCount,
            int colCount, string style = "tableStyleLight1", bool isAutoFit = true)
        {
            Range rng;
            object cell1 = workSheet.Cells[x, y];
            object cell2 = workSheet.Cells[x + rowCount, colCount];
            rng = workSheet.get_Range(cell1, cell2);
            rng.Select();
            rng.Worksheet.ListObjects.AddEx(
                SourceType: XlListObjectSourceType.xlSrcRange,
                Source: rng,
                XlListObjectHasHeaders: XlYesNoGuess.xlYes,
                TableStyleName: style);
            if (isAutoFit)
            {
                rng.EntireColumn.AutoFit();
            }
            workSheet.Cells[x, y].Select();
        }
    }
}
