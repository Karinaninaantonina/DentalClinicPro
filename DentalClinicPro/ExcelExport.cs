using System;
using System.Data;
using ClosedXML.Excel;

namespace DentalClinicPro
{
    /// <summary>
    /// Формування Excel-кошторису плану лікування за допомогою бібліотеки ClosedXML.
    /// </summary>
    public static class ExcelExport
    {
        private static readonly XLColor HeaderBlue = XLColor.FromArgb(20, 60, 110);
        private static readonly XLColor StageBlue = XLColor.FromArgb(225, 240, 252);
        private static readonly XLColor TotalBlue = XLColor.FromArgb(187, 222, 251);
        // Значення в комірки Excel записуються як double (тип числа в Excel)
        private const string MoneyFormat = "#,##0.00 \"грн\"";

        /// <param name="stages">Колонки: id, stage_number, name, planned_date, status</param>
        /// <param name="items">Колонки: stage_id, service_name, tooth_numbers, quantity, unit_price</param>
        /// <returns>Загальна вартість плану</returns>
        public static decimal ExportEstimate(string filePath, string patientName, string doctorName,
            string planTitle, DataTable stages, DataTable items)
        {
            using (XLWorkbook workbook = new XLWorkbook())
            {
                IXLWorksheet sheet = workbook.Worksheets.Add("Кошторис");
                sheet.Style.Font.FontName = "Segoe UI";
                sheet.Style.Font.FontSize = 10;

                // --- Шапка документа ---
                sheet.Cell("A1").Value = "Dental Clinic Pro";
                sheet.Range("A1:F1").Merge();
                sheet.Cell("A1").Style.Font.SetBold().Font.SetFontSize(18).Font.SetFontColor(HeaderBlue);

                sheet.Cell("A2").Value = "Кошторис плану лікування";
                sheet.Range("A2:F2").Merge();
                sheet.Cell("A2").Style.Font.SetBold().Font.SetFontSize(14);

                WriteInfo(sheet, 4, "Пацієнт:", patientName);
                WriteInfo(sheet, 5, "Лікар:", doctorName);
                WriteInfo(sheet, 6, "План лікування:", planTitle);
                WriteInfo(sheet, 7, "Дата формування:", DateTime.Now.ToString("dd.MM.yyyy HH:mm"));

                // --- Заголовок таблиці ---
                int row = 9;
                string[] headers = { "№", "Етап / процедура", "Номери зубів", "Кількість", "Ціна", "Вартість" };
                for (int i = 0; i < headers.Length; i++)
                    sheet.Cell(row, i + 1).Value = headers[i];

                IXLRange headerRange = sheet.Range(row, 1, row, 6);
                headerRange.Style.Font.SetBold().Font.SetFontColor(XLColor.White);
                headerRange.Style.Fill.SetBackgroundColor(HeaderBlue);
                headerRange.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                int tableStart = row;
                row++;

                decimal planTotal = 0;

                // --- Етапи та їх позиції ---
                foreach (DataRow stage in stages.Rows)
                {
                    int stageId = Convert.ToInt32(stage["id"]);
                    string stageTitle = "Етап " + stage["stage_number"] + " — " + stage["name"] +
                                        " (" + Convert.ToDateTime(stage["planned_date"]).ToString("dd.MM.yyyy") +
                                        ", " + stage["status"] + ")";

                    sheet.Cell(row, 1).Value = Convert.ToInt32(stage["stage_number"]);
                    sheet.Cell(row, 2).Value = stageTitle;
                    sheet.Range(row, 2, row, 6).Merge();
                    sheet.Range(row, 1, row, 6).Style.Fill.SetBackgroundColor(StageBlue).Font.SetBold();
                    row++;

                    decimal stageTotal = 0;
                    int number = 1;
                    foreach (DataRow item in items.Select("stage_id = " + stageId))
                    {
                        int quantity = Convert.ToInt32(item["quantity"]);
                        decimal price = Convert.ToDecimal(item["unit_price"]);
                        decimal sum = quantity * price;
                        stageTotal += sum;

                        sheet.Cell(row, 1).Value = stage["stage_number"] + "." + number;
                        sheet.Cell(row, 2).Value = item["service_name"].ToString();
                        sheet.Cell(row, 3).Value = item["tooth_numbers"] == DBNull.Value ? "—" : item["tooth_numbers"].ToString();
                        sheet.Cell(row, 4).Value = quantity;
                        sheet.Cell(row, 5).Value = (double)price;
                        sheet.Cell(row, 6).Value = (double)sum;
                        row++;
                        number++;
                    }

                    sheet.Cell(row, 1).Value = "Разом за етапом " + stage["stage_number"] + ":";
                    sheet.Range(row, 1, row, 5).Merge();
                    sheet.Cell(row, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                    sheet.Cell(row, 6).Value = (double)stageTotal;
                    sheet.Range(row, 1, row, 6).Style.Font.SetItalic().Font.SetBold();
                    row++;

                    planTotal += stageTotal;
                }

                // --- Загальна вартість ---
                sheet.Cell(row, 1).Value = "ЗАГАЛЬНА ВАРТІСТЬ ЛІКУВАННЯ:";
                sheet.Range(row, 1, row, 5).Merge();
                sheet.Cell(row, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Right);
                sheet.Cell(row, 6).Value = (double)planTotal;
                IXLRange totalRange = sheet.Range(row, 1, row, 6);
                totalRange.Style.Font.SetBold().Font.SetFontSize(12);
                totalRange.Style.Fill.SetBackgroundColor(TotalBlue);

                // Межі таблиці та грошовий формат
                IXLRange table = sheet.Range(tableStart, 1, row, 6);
                table.Style.Border.SetOutsideBorder(XLBorderStyleValues.Medium);
                table.Style.Border.SetInsideBorder(XLBorderStyleValues.Thin);
                table.Style.Border.SetOutsideBorderColor(HeaderBlue);
                sheet.Range(tableStart + 1, 5, row, 6).Style.NumberFormat.Format = MoneyFormat;
                sheet.Range(tableStart + 1, 4, row, 4).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
                sheet.Range(tableStart + 1, 1, row, 1).Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                // --- Місце для підписів ---
                row += 3;
                sheet.Cell(row, 1).Value = "Підпис лікаря:";
                sheet.Cell(row, 2).Value = "____________________ / " + doctorName;
                row += 2;
                sheet.Cell(row, 1).Value = "Підпис пацієнта:";
                sheet.Cell(row, 2).Value = "____________________ / " + patientName;
                row += 2;
                sheet.Cell(row, 1).Value = "Ціни в кошторисі фіксуються на дату складання плану.";
                sheet.Cell(row, 1).Style.Font.SetItalic().Font.SetFontColor(XLColor.Gray);

                // Ширина колонок та параметри друку
                sheet.Column(1).Width = 16;
                sheet.Column(2).Width = 48;
                sheet.Column(3).Width = 16;
                sheet.Column(4).Width = 11;
                sheet.Column(5).Width = 16;
                sheet.Column(6).Width = 18;
                sheet.PageSetup.PageOrientation = XLPageOrientation.Portrait;
                sheet.PageSetup.FitToPages(1, 0);

                workbook.SaveAs(filePath);
                return planTotal;
            }
        }

        private static void WriteInfo(IXLWorksheet sheet, int row, string caption, string value)
        {
            sheet.Cell(row, 1).Value = caption;
            sheet.Cell(row, 1).Style.Font.SetBold();
            sheet.Cell(row, 2).Value = value;
            sheet.Range(row, 2, row, 6).Merge();
        }
    }
}
