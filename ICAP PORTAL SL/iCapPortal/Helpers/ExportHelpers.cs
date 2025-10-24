using ClosedXML.Excel;
using DirecLayer;
using DomainLayer.ViewModels;
using iCapPortal.Models;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Objects;
using System.IO;
using System.Linq;
using System.Web;

namespace iCapPortal.Helpers
{
    public class ExportHelpers
    {
        public static ApplicationDbContext db = new ApplicationDbContext();
        public static MsSqlAccess sql = new MsSqlAccess();
        public static SAPAccess sap = new SAPAccess();
        public static QueryHelper query = new QueryHelper();
        #region Export
        public static string ExportData(ReportViewModel model)
        {
            try
            {
                var FileType = "XLSX";

                if (FileType.ToUpper() == "XLSX")
                {
                    XLWorkbook wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("Tank Level Monitoring");


                    ws = DesignWorkSheet(ws, model);
                    //Setup Column Color
                    //ws.Columns(1, 2).Style.Fill.BackgroundColor = XLColor.Yellow;
                    //ws.Column(3).Style.Fill.BackgroundColor = XLColor.Cyan;
                    //ws.Column(6).Style.Fill.BackgroundColor = XLColor.Cyan;
                    //ws.Column(5).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                    //ws.Column(8).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                    //ws.Column(9).Style.Fill.BackgroundColor = XLColor.Red;
                    //ws.Column(10).Style.Fill.BackgroundColor = XLColor.LightSkyBlue;


                    //Title


                    //Header
                    //ws.Cell(2, 3).Value = "TANK 1";
                    //ws.Cell(2, 6).Value = "TANK 2";
                    //ws.Cell(2, 9).Value = "CONSUMPTION";
                    //ws.Cell(2, 10).Value = "TOTAL STOCK";
                    //ws.Range(2, 3, 2, 5).Merge();
                    //ws.Range(2, 6, 2, 8).Merge();
                    //ws.Range(2, 1, 2, 9).AddToNamed("Header");
                    //ws.Cell(2, 10).AddToNamed("Total");
                    ////SubHeader
                    //ws.Cell(3, 1).Value = "DATE";
                    //ws.Cell(3, 2).Value = "PERSONNEL";

                    //ws.Cell(3, 3).Value = "%";
                    //ws.Cell(3, 4).Value = "LT";
                    //ws.Cell(3, 5).Value = "KG";

                    //ws.Cell(3, 6).Value = "%";
                    //ws.Cell(3, 7).Value = "LT";
                    //ws.Cell(3, 8).Value = "KG";

                    //ws.Cell(3, 10).Value = "KG";
                    //ws.Cell(3, 3).AddToNamed("Percentage");
                    //ws.Cell(3, 6).AddToNamed("Percentage");
                    //ws.Cell(3, 5).AddToNamed("Kilo");
                    //ws.Cell(3, 8).AddToNamed("Kilo");
                    //ws.Cell(3, 9).AddToNamed("Consumption");
                    //ws.Cell(3, 10).AddToNamed("Total");
                    //ws.Column(4).Hide();
                    //ws.Column(7).Hide();
                    //ws.Range(3, 1, 3, 2).AddToNamed("SubHeader1");
                    //ws.Range(2, 1, 2, 9).AddToNamed("Header");
                    //ws.Range(3, 1, 3, 2).Columns().Style.Fill.BackgroundColor = XLColor.Yellow;

                    //var rangeWithPeople = ws.Cell(4, 1).InsertData(people.AsEnumerable());
                    //var count = 4;
                    //if (model.Records.Any())
                    //{
                    //    foreach (var item in model.Records)
                    //    {
                    //        ws.Cell(count, 1).AddToNamed("SubHeader1").Value = $@"{item.ReadDate}";
                    //        ws.Cell(count, 2).AddToNamed("SubHeader1").Value = item.Personnel;
                    //        ws.Cell(count, 3).AddToNamed("Percentage").Value = item.Tank1Percent;
                    //        ws.Cell(count, 4).Value = item.Tank1SubTotal;
                    //        ws.Cell(count, 5).AddToNamed("Kilo").Value = item.Tank1Kg;
                    //        ws.Cell(count, 6).AddToNamed("Percentage").Value = item.Tank2Percent;
                    //        ws.Cell(count, 7).Value = item.Tank2SubTotal;
                    //        ws.Cell(count, 8).AddToNamed("Kilo").Value = item.Tank2Kg;
                    //        ws.Cell(count, 9).AddToNamed("Consumption").Value = item.Consumption;
                    //        ws.Cell(count, 10).AddToNamed("Total").Value = Convert.ToDouble(item.Tank1Kg) + Convert.ToDouble(item.Tank2Kg);
                    //        count++;
                    //    }
                    //}

                    wb.NamedRanges.NamedRange("Titles").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    wb.NamedRanges.NamedRange("Header").Ranges.Style = DesignExcel(wb, XLColor.LightBrown);
                    wb.NamedRanges.NamedRange("SubHeader1").Ranges.Style = DesignExcel(wb, XLColor.Yellow);
                    wb.NamedRanges.NamedRange("Percentage").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    wb.NamedRanges.NamedRange("Kilo").Ranges.Style = DesignExcel(wb, XLColor.LightSalmon);
                    wb.NamedRanges.NamedRange("Consumption").Ranges.Style = DesignExcel(wb, XLColor.Red);
                    wb.NamedRanges.NamedRange("Total").Ranges.Style = DesignExcel(wb, XLColor.LightSkyBlue);
                    ws.Columns().AdjustToContents();


                    wb.SaveAs($@"G:\SAMPLE FILES\{model.CardCode}{DateTime.Now.ToString("mmddyy")}.xlsx");
                    //wb.SaveAs($@"{PathDirectory}\{name}.{extension}");
                }

                return $@"{model.CardCode}{DateTime.Now.ToString("mmddyy")}.xlsx";
            }
            catch (Exception ex)
            {
                return "error";
            }

        }


        public static string MeterReadingExportData(List<ReportViewModel.MeterReadingReports> model, string path)
        {
            try
            {
                var FileType = "XLSX";

                if (FileType.ToUpper() == "XLSX")
                {
                    XLWorkbook wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("List of Meter Reading Report");


                    ws = DesignWorkSheetForReports(ws, model);
                  
                    //wb.NamedRanges.NamedRange("Titles").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    //wb.NamedRanges.NamedRange("Header").Ranges.Style = DesignExcel(wb, XLColor.LightBrown);
                    //wb.NamedRanges.NamedRange("SubHeader1").Ranges.Style = DesignExcel(wb, XLColor.Yellow);
                    //wb.NamedRanges.NamedRange("Percentage").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    //wb.NamedRanges.NamedRange("Kilo").Ranges.Style = DesignExcel(wb, XLColor.LightSalmon);
                    //wb.NamedRanges.NamedRange("Consumption").Ranges.Style = DesignExcel(wb, XLColor.Red);
                    //wb.NamedRanges.NamedRange("Total").Ranges.Style = DesignExcel(wb, XLColor.LightSkyBlue);
                    ws.Columns().AdjustToContents();

                    //SaveFileDialog saveFileDialog1 = new SaveFileDialog();
                    //saveFileDialog1.Filter = "Excel|*.xls|Excel 2010|*.xlsx"; ;
                    //saveFileDialog1.Title = "Save the Excel File";
                    //saveFileDialog1.FileName = "Order25.xlsx";

                    //if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                    //{
                    //    xlWorkBook.SaveAs(saveFileDialog1.FileName);
                    //}
                    wb.SaveAs($@"{path}{"MeterReadingReport_"}{DateTime.Now.ToString("MMddyyyy")}.xlsx");
                    //wb.SaveAs($@"{PathDirectory}\{name}.{extension}");
                    string fileName = "test.txt";
                    string textToAdd = "Example text in file";

                    FileStream fs = null;
                    try
                    {
                        fs = new FileStream(fileName, FileMode.CreateNew);
                        using (StreamWriter writer = new StreamWriter(fs))
                        {
                            writer.Write(textToAdd);
                        }
                    }
                    finally
                    {
                        if (fs != null)
                            fs.Dispose();
                    }

                }



                ////Create an instance of ExcelEngine
                //using (ExcelEngine excelEngine = new ExcelEngine())
                //{
                //    //Set the default application version as Excel 2016
                //    excelEngine.Excel.DefaultVersion = ExcelVersion.Excel2016;

                //    //Create a workbook with a worksheet
                //    IWorkbook workbook = excelEngine.Excel.Workbooks.Create(1);

                //    //Access first worksheet from the workbook instance
                //    IWorksheet worksheet = workbook.Worksheets[0];

                //    //Insert sample text into cell “A1”
                //    worksheet.Range["A1"].Text = "Hello World";

                //    //Save the workbook to disk in xlsx format
                //    workbook.SaveAs("Sample.xlsx", ExcelSaveType.SaveAsXLS, HttpContext.ApplicationInstance.Response, ExcelDownloadType.Open);
                //}


                return "Success";
            }
            catch (Exception ex)
            {
                return "error";
            }

        }



        public static string ExportData2(ReportViewModel model, string DateRange,string path)
        {
            try
            {
                var FileType = "XLSX";

                if (FileType.ToUpper() == "XLSX")
                {
                    XLWorkbook wb = new XLWorkbook();
                    var ws = wb.Worksheets.Add("Tank Level Monitoring");

                    ws = DesignWorkSheet2(ws, model, DateRange);

                    wb.NamedRanges.NamedRange("Titles").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    wb.NamedRanges.NamedRange("Header").Ranges.Style = DesignExcel(wb, XLColor.LightBrown);
                    wb.NamedRanges.NamedRange("SubHeader1").Ranges.Style = DesignExcel(wb, XLColor.Yellow);
                    wb.NamedRanges.NamedRange("Percentage").Ranges.Style = DesignExcel(wb, XLColor.Cyan);
                    wb.NamedRanges.NamedRange("Kilo").Ranges.Style = DesignExcel(wb, XLColor.LightSalmon);
                    wb.NamedRanges.NamedRange("Consumption").Ranges.Style = DesignExcel(wb, XLColor.Red);
                    wb.NamedRanges.NamedRange("Total").Ranges.Style = DesignExcel(wb, XLColor.LightSkyBlue);
                    ws.Columns().AdjustToContents();

                    //using (MemoryStream memoryStream = SaveWorkbookToMemoryStream(wb))
                    //{
                    //    File.WriteAllBytes($@"{model.CardCode}{DateTime.Now.ToString("mmddyy")}.xlsx", memoryStream.ToArray());
                    //}

                    wb.SaveAs($@"{path}{model.CardCode}{DateTime.Now.ToString("mmddyy")}.xlsx");

                }

                return $@"{model.CardCode}{DateTime.Now.ToString("mmddyy")}.xlsx";
            }
            catch (Exception ex)
            {
                return "error";
            }

        }

        public static MemoryStream SaveWorkbookToMemoryStream(XLWorkbook workbook)
        {
            using (MemoryStream stream = new MemoryStream())
            {
                workbook.SaveAs(stream, new ClosedXML.Excel.SaveOptions { EvaluateFormulasBeforeSaving = false, GenerateCalculationChain = false, ValidatePackage = false });
                return stream;
            }
        }


        public static bool ExportDataReport2(ReportViewModel model, string DateRange)
        {
            try
            {
                var FileType = "XLSX";
                DataTable data = new DataTable();
                if (FileType.ToUpper() == "XLSX")
                {
                    XLWorkbook wb = new XLWorkbook();
                    data = sql.GetData(query.GetBPNameByCardCode(DateRange), sql.GetConnection("ICapWeb"));
                    var ws = wb.Worksheets.Add("REPORT 2 - Delivery Summary");
                    ws = DesignWorkSheetReport2New(ws, model, DateRange, data);
                    ws.Columns().AdjustToContents();

                    //using (MemoryStream memoryStream = SaveWorkbookToMemoryStream(wb))
                    //{
                    //    File.WriteAllBytes($@"DeliverySummary-{DateTime.Now.ToString("mmddyy")}.xlsx", memoryStream.ToArray());
                    //}

                    wb.SaveAs($@"G:\SAMPLE FILES\DeliverySummary-{DateTime.Now.ToString("mmddyy")}.xlsx");
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }


        public static bool ExportDataReport3(ReportViewModel model, string DateRange)
        {
            try
            {
                var FileType = "XLSX";
                DataTable data = new DataTable();
                if (FileType.ToUpper() == "XLSX")
                {
                    XLWorkbook wb = new XLWorkbook();
                    data = sql.GetData(query.GetBPNameByCardCode(DateRange), sql.GetConnection("ICapWeb"));
                    var ws = wb.Worksheets.Add("REPORT 3 - Delivery Summary");

                    foreach(var item in model.BpList)
                    {
                        var CardName = sql.GetData(query.GetStoreBySerial(item.CardCode), sql.GetConnection("SAP")).AsEnumerable()
                            .Select(y => y["CardFName"]).FirstOrDefault().ToString();
                        ws = DesignWorkSheetReport3(ws, model, DateRange, data, item.CardCode);
                        ws.Columns().AdjustToContents();
                        wb.SaveAs($@"G:\SAMPLE FILES\Report3-{CardName}{DateTime.Now.ToString("mmddyy")}.xlsx");
                    }
                  
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }



        public static IXLStyle DesignExcel(XLWorkbook excel, XLColor color)
        {
            var titlesStyle = excel.Style;
            titlesStyle.Font.Bold = true;
            titlesStyle.Font.FontSize = 16;
            titlesStyle.Border.TopBorder = XLBorderStyleValues.Thin;
            titlesStyle.Border.InsideBorder = XLBorderStyleValues.Thin;
            titlesStyle.Border.OutsideBorder = XLBorderStyleValues.Thin;
            titlesStyle.Border.LeftBorder = XLBorderStyleValues.Thin;
            titlesStyle.Border.RightBorder = XLBorderStyleValues.Thin;
            titlesStyle.Border.BottomBorder = XLBorderStyleValues.Thin;
            titlesStyle.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
            titlesStyle.Fill.BackgroundColor = color;
            return titlesStyle;
        }

        public static IXLWorksheet DesignWorkSheetForReports(IXLWorksheet ws, List<ReportViewModel.MeterReadingReports> arr)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var row = 3;
            var col = 1;
            var count = 1;
            ws.Cell(2, 1).Value = "Store (Site)";
            ws.Cell(2, 1).Style.Font.FontSize = 16;
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 2).Value = "Tenant";
            ws.Cell(2, 2).Style.Font.FontSize = 16;
            ws.Cell(2, 2).Style.Font.Bold = true;
            ws.Cell(2, 3).Value = "Pressure Type";
            ws.Cell(2, 3).Style.Font.FontSize = 16;
            ws.Cell(2, 3).Style.Font.Bold = true;
            ws.Cell(2, 4).Value = "UOM Code";
            ws.Cell(2, 4).Style.Font.FontSize = 16;
            ws.Cell(2, 4).Style.Font.Bold = true;
            ws.Cell(2, 5).Value = "Conversion Factor";
            ws.Cell(2, 5).Style.Font.FontSize = 16;
            ws.Cell(2, 5).Style.Font.Bold = true;
            ws.Cell(2, 6).Value = "Inventory UOM";
            ws.Cell(2, 6).Style.Font.FontSize = 16;
            ws.Cell(2, 6).Style.Font.Bold = true;
            ws.Cell(2, 7).Value = "Billing UOM";
            ws.Cell(2, 7).Style.Font.FontSize = 16;
            ws.Cell(2, 7).Style.Font.Bold = true;
            ws.Cell(2, 8).Value = "Gas Meter Reading Date";
            ws.Cell(2, 8).Style.Font.FontSize = 16;
            ws.Cell(2, 8).Style.Font.Bold = true;
            ws.Cell(2, 9).Value = "Previous Reading";
            ws.Cell(2, 9).Style.Font.FontSize = 16;
            ws.Cell(2, 9).Style.Font.Bold = true;
            ws.Cell(2, 10).Value = "Present Reading";
            ws.Cell(2, 10).Style.Font.FontSize = 16;
            ws.Cell(2, 10).Style.Font.Bold = true;
            ws.Cell(2, 11).Value = "Consumption";
            ws.Cell(2, 11).Style.Font.FontSize = 16;
            ws.Cell(2, 11).Style.Font.Bold = true;
            ws.Cell(2, 12).Value = "Method";
            ws.Cell(2, 12).Style.Font.FontSize = 16;
            ws.Cell(2, 12).Style.Font.Bold = true;
            ws.Cell(2, 13).Value = "Remarks";
            ws.Cell(2, 13).Style.Font.FontSize = 16;
            ws.Cell(2, 13).Style.Font.Bold = true;
            foreach (var item in arr)
            {
                //Title
                var startcol = col;
                ws.Cell(row, 1).Value = item.Store;
                ws.Cell(row, 2).Value = item.Tenant;
                ws.Cell(row, 3).Value = item.Pressure;
                ws.Cell(row, 4).Value = item.UoM;
                ws.Cell(row, 5).Value = item.ConvertionFactor;
                ws.Cell(row, 6).Value = item.InventoryUom;
                ws.Cell(row, 7).Value = item.BillingUom;
                ws.Cell(row, 8).Value = item.ScannedDate;
                ws.Cell(row, 9).Value = item.U_Previous;
                ws.Cell(row, 10).Value = item.U_Present;
                ws.Cell(row, 11).Value = item.U_Consumption;
                ws.Cell(row, 12).Value = item.Method;
                ws.Cell(row, 13).Value = item.Remarks;
                row++;
            }
            ws.Range(2, 1, 2, col).AddToNamed("Header");
            ws.Range(1, 1, 1, col + 1).Merge().AddToNamed("Titles");
            return ws;
        }


        public static IXLWorksheet DesignWorkSheet(IXLWorksheet ws, ReportViewModel model)
        {
            DateTime now = DateTime.Now;
            var startDate = new DateTime(now.Year, now.Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            var row = 3;
            var col = 1;
            var count = 1;
            ws.Cell(2, 1).Value = "Store (Site)";
            ws.Cell(2, 1).Style.Font.FontSize = 16;
            ws.Cell(2, 1).Style.Font.Bold = true;
            ws.Cell(2, 2).Value = "Tenant";
            ws.Cell(2, 3).Value = "Pressure Type";
            ws.Cell(2, 4).Value = "UOM Code";
            ws.Cell(2, 5).Value = "Conversion Factor";
            ws.Cell(2, 6).Value = "Inventory UOM";
            ws.Cell(2, 7).Value = "Billing UOM";
            ws.Cell(2, 8).Value = "Gas Meter Reading Date";
            ws.Cell(2, 9).Value = "Previous Reading";
            ws.Cell(2, 10).Value = "Present Reading";
            ws.Cell(2, 11).Value = "Consumption";
            ws.Cell(2, 12).Value = "Method";
            ws.Cell(2, 13).Value = "Remarks";
            foreach (var item in model.MeterReadingReportss)
            {
                //Title
                var startcol = col;
                ws.Cell(row, 1).Value = item.Store;
                ws.Cell(row, 2).Value = item.Tenant;
                ws.Cell(row, 3).Value = item.Pressure;
                ws.Cell(row, 4).Value = item.UoM;
                ws.Cell(row, 5).Value = item.ConvertionFactor;
                ws.Cell(row, 6).Value = item.InventoryUom;
                ws.Cell(row, 7).Value = item.BillingUom;
                ws.Cell(row, 8).Value = item.ScannedDate;
                ws.Cell(row, 9).Value = item.U_Previous;
                ws.Cell(row, 10).Value = item.U_Present;
                ws.Cell(row, 11).Value = item.U_Consumption;
                ws.Cell(row, 12).Value = item.Method;
                ws.Cell(row, 13).Value = item.Remarks;
                row++;
            }
            ws.Range(2, 1, 2, col).AddToNamed("Header");
            ws.Range(1, 1, 1, col + 1).Merge().AddToNamed("Titles");
            return ws;
        }

        public static IXLWorksheet DesignWorkSheet2(IXLWorksheet ws, ReportViewModel model, string DateRange)
        {
            DateTime now = DateTime.Now;
            var date = DateRange.Split('-');
            var startDate = Convert.ToDateTime(date[0].Trim().ToString());
            var endDate = Convert.ToDateTime(date[1].Trim().ToString());

            var col = 3;
            var startdefcol = 1;

            foreach (var item2 in model.BpList)
            {
                var whs = sql.GetData(query.GetReportWhs(item2.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(x => new
                {
                    WhsCode = x["WhsCode"].ToString(),
                    Store = x["U_Store"].ToString(),
                    TankNum = x["U_TankNum"].ToString(),
                    Serial = x["U_SerialNo"].ToString(),
                }).ToList();

                var CardName = sql.GetData(query.GetBpName(item2.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(y => y["CardFName"]).FirstOrDefault().ToString();

                var count = 1;
                ws.Columns(col - 2, col - 1).Style.Fill.BackgroundColor = XLColor.Yellow;
                ws.Cell(1, col - 2).Value = CardName;
                ws.Cell(3, col - 2).Value = "DATE";
                ws.Cell(3, col - 1).Value = "PERSONNEL";
                foreach (var item in whs)
                {
                    //Title
                    var startcol = col;
                    ws.Cell(2, col).Value = $@"TANK {count}";
                    count++;
                    //Header
                    ws.Cell(3, col).AddToNamed("Percentage").Value = "%";
                    ws.Column(col).Style.Fill.BackgroundColor = XLColor.Cyan;
                    col++;
                    ws.Cell(3, col).Value = "LT";
                    ws.Column(col).Hide();
                    col++;
                    ws.Cell(3, col).AddToNamed("Kilo").Value = "KG";
                    ws.Column(col).Style.Fill.BackgroundColor = XLColor.LightSalmon;
                    ws.Range(2, startcol, 2, col).Merge();

                    //Header

                    //Rows
                    var row = 4;

                    var gastank = db.GasTanks.Where(x => x.Serial == item.Serial && (x.ReadDate >= startDate && x.ReadDate <= endDate)).OrderBy(x => x.ReadDate).ToList();
                    decimal consumption = 0;
                    decimal newConsump = 0;
                    decimal liters = 0;
                    foreach (var rows in gastank)
                    {

                        var rowcolstart = startcol;
                        var _liters = sql.GetData(query.GetTankLiters(/*item.WhsCode*/"40010021", rows.Reading),
                        sql.GetConnection("SAP")).AsEnumerable() is null ? "0" : sql.GetData(query.GetTankLiters(/*item.WhsCode*/"40010021", rows.Reading),
                        sql.GetConnection("SAP")).AsEnumerable().Select(y => y["Liters"]).FirstOrDefault();
                        ws.Cell(row, startdefcol).AddToNamed("SubHeader1").Value = $@"{rows.ReadDate.ToString("dd-MMMM")}";
                        ws.Cell(row, startdefcol).AddToNamed("SubHeader1").DataType = XLDataType.DateTime;
                        ws.Cell(row, startdefcol + 1).AddToNamed("SubHeader1").Value = rows.AssignedTechnician;
                        ws.Cell(row, rowcolstart).AddToNamed("Percentage").Value = rows.Reading;
                        ws.Column(rowcolstart).Style.Fill.BackgroundColor = XLColor.LightSkyBlue;
                        rowcolstart++;
                        ws.Cell(row, rowcolstart).Value = Convert.ToString(_liters);
                        rowcolstart++;
                        ws.Cell(row, rowcolstart).AddToNamed("Kilo").Value = (Convert.ToDouble(_liters) * 0.559).ToString();
                        consumption = Convert.ToDecimal(consumption) - Convert.ToDecimal((Convert.ToDouble(_liters) * 0.559).ToString());
                        rowcolstart++;
                        newConsump = Convert.ToDecimal(consumption) - Convert.ToDecimal((Convert.ToDouble(_liters) * 0.559).ToString());
                        if (row == 4)
                        {
                            ws.Cell(row, rowcolstart).AddToNamed("Consumption").Value = "";
                        }
                        else
                        {
                            ws.Cell(row, rowcolstart).AddToNamed("Consumption").Value = Convert.ToDecimal(consumption + newConsump).ToString();
                        }
                        liters = Convert.ToDecimal(Convert.ToDecimal((Convert.ToDouble(_liters) * 0.559).ToString()) + liters);
                        rowcolstart++;
                        ws.Cell(row, rowcolstart).AddToNamed("Total").Value = Convert.ToDecimal(liters).ToString();
                        row++;
                    }
                    //Rows
                    col++;
                }

                ws.Range(3, startdefcol, 3, startdefcol + 1).AddToNamed("SubHeader1");
                ws.Column(col).Style.Fill.BackgroundColor = XLColor.Red;
                ws.Column(col + 1).Style.Fill.BackgroundColor = XLColor.LightSkyBlue;
                ws.Range(2, startdefcol, 2, col).AddToNamed("Header");
                ws.Range(1, startdefcol, 1, col + 1).Merge().AddToNamed("Titles");
                ws.Cell(3, col).AddToNamed("Consumption");
                ws.Cell(3, col + 1).AddToNamed("Total");
                ws.Cell(3, col + 1).Value = "KG";
                ws.Cell(2, col + 1).AddToNamed("Total");
                ws.Cell(2, col).Value = "CONSUMPTION";
                ws.Cell(2, col + 1).Value = "TOTAL STOCK";
                startdefcol = col + 3;
                ws.Cell(2, startdefcol - 1).Style.Fill.BackgroundColor = XLColor.White;
                col = col + 5;

            }

            return ws;
        }




        public static IXLWorksheet DesignWorkSheetReport2New(IXLWorksheet ws, ReportViewModel model, string DateRange, DataTable dt)
        {
            XLWorkbook.DefaultStyle.Font.FontName = "Arial";
            XLWorkbook.DefaultStyle.Font.FontSize = 18;
            ws.Style.Font.SetFontName("Arial").Font.SetFontSize(9);
            ws.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);
         

            var col = 2;
            var col2 = 1;
            var TotalColumn = ws.Column(2);
            //header
            ws.Row(1).InsertRowsAbove(3);
            ws.Rows(1, 1).Style.Fill.BackgroundColor = XLColor.Yellow;
            ws.Range("A1").Value = "REPORT NO.2";
            ws.Range("A1").Style.Border.RightBorder = XLBorderStyleValues.Thin;
            ws.Range("A1").Style.Font.SetFontName("Arial").Font.SetFontSize(20);
            ws.Range("A1").Style.Font.Bold = true;
            ws.Cell(2, col - 1).Value = "DATE";
            ws.Cell(2, col - 1).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col - 1).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col - 1).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col - 1).Style.Border.RightBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col - 1).Style.Font.Bold = true;
            // ws.Cell(2, col - 1).Value = "TOTAL KG";
            // ws.Cell(2, col - 1).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
            ws.Cell(2, col).Value = $@"STATIONS:";
            ws.Cell(2, col).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;
            ws.Cell(2, col).Style.Font.Bold = true;
            ws.Cell(37, 1).Value = "TOTAL:";
            ws.Rows(37, 37).Style.Font.Bold = true;
            ws.Rows(37, 37).Style.Border.TopBorder = XLBorderStyleValues.Thin;
            ws.Rows(37, 37).Style.Border.BottomBorder = XLBorderStyleValues.Double;
            ws.Rows(37, 37).Style.Font.SetFontName("Arial").Font.SetFontSize(11);
            ws.Cell(2, col - 1).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
            ws.Cell(2, col).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
            ws.Cell(5, 1).Value = dt.Rows;

            foreach (DataColumn column in dt.Columns)
            {
                ws.Cell(3, col2).Value = column.ColumnName;
                ws.Cell(3, col2).Style.Fill.BackgroundColor = XLColor.Violet;
                ws.Cell(3, col2).Style.Font.Bold = true;
                ws.Cell(3, col2).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                ws.Cell(3, col2).Style.NumberFormat.Format = "$ #,##0.00";
                ws.Cell(3, col2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                ws.Cell(3, col2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                ws.Cell(3, col2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                ws.Cell(3, col2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                if ("Dates" == column.ColumnName)
                {
                    ws.Cell(3, col2).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col2).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col2).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col2).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col2).Style.Fill.BackgroundColor = XLColor.White;
                    ws.Cell(3, col2).Style.Font.FontColor = XLColor.White;
                }
                col2++;
            }
            return ws;
        }




        public static IXLWorksheet DesignWorkSheetReport3(IXLWorksheet ws, ReportViewModel model, string DateRange, DataTable dt, string code)
        {
            foreach (var item in model.BpList)
            {
                if(item.CardCode == code)
                {
                    XLWorkbook.DefaultStyle.Font.FontName = "Arial";
                    XLWorkbook.DefaultStyle.Font.FontSize = 18;
                    ws.Style.Font.SetFontName("Arial").Font.SetFontSize(9);
                    ws.Style.Alignment.SetHorizontal(XLAlignmentHorizontalValues.Center);

                    var col = 2;
                    var col2 = 1;
                    var TotalColumn = ws.Column(2);
                    //header
                    ws.Row(1).InsertRowsAbove(3);
                    ws.Rows(1, 1).Style.Fill.BackgroundColor = XLColor.SkyBlue;
                    ws.Cell("A1").Value = "CUSTOMER:";
                    ws.Range("A1:B1").Merge();
                    ws.Range("A1").Style.Font.SetFontName("Arial").Font.SetFontSize(10);


                    ws.Rows(2, 2).Style.Fill.BackgroundColor = XLColor.Yellow;
                    ws.Cell("A2").Value = "REPORT NO.3";
                    ws.Range("A2:C2").Merge();
                    ws.Range("A2").Style.Font.SetFontName("Arial").Font.SetFontSize(22);
                    ws.Range("A2").Style.Font.Bold = true;
                    ws.Cell("A3").Value = "   DATE   ";
                    ws.Range("A3").Style.Font.Bold = true;
                    ws.Range("A3:A4").Merge();
                    ws.Column(1).AdjustToContents();
                    ws.Rows(3, 3).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    ws.Rows(4, 4).Style.Fill.BackgroundColor = XLColor.LightGreen;
                    ws.Range("A3:A4").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range("A3:A4").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range("A3:A4").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range("A3:A4").Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell(3, col).Value = $@"DELIVERY";
                    ws.Cell(3, col).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(3, col).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, col).Value = $@"TICKET NO.";
                    ws.Cell(4, col).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, col).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, col).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, col).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, col).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell(3, 3).Value = $@"TRUCK";
                    ws.Cell(3, 3).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(3, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 3).Value = $@"READING (KG)";
                    ws.Cell(4, 3).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 3).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 3).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 3).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 3).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    //TANK 1
                    ws.Cell("D3").Value = $@"TANK LEVEL 1";
                    ws.Range("D3:G3").Merge();
                    ws.Cell(3, 4).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Range("D3:G3").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range("D3:G3").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range("D3:G3").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range("D3:G3").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 4).Value = $@"BEG.";
                    ws.Cell(4, 4).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 4).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 4).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 4).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 4).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 5).Value = $@"CALIBRATION";
                    ws.Cell(4, 5).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 5).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 5).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 5).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 5).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 6).Value = $@"END";
                    ws.Cell(4, 6).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 6).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 6).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 6).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 6).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 7).Value = $@"CALIBRATION";
                    ws.Cell(4, 7).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 7).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 7).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 7).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 7).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    //TANK 2
                    ws.Cell("H3").Value = $@"TANK LEVEL 2";
                    ws.Range("H3:K3").Merge();
                    ws.Range("H3:K3").Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Range("H3:K3").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range("H3:K3").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range("H3:K3").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range("H3:K3").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 8).Value = $@"BEG.";
                    ws.Cell(4, 8).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 8).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 8).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 8).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 8).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 9).Value = $@"CALIBRATION";
                    ws.Cell(4, 9).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 9).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 9).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 9).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 9).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 10).Value = $@"END";
                    ws.Cell(4, 10).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 10).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 10).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 10).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 10).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 11).Value = $@"CALIBRATION";
                    ws.Cell(4, 11).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 11).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 11).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 11).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 11).Style.Border.RightBorder = XLBorderStyleValues.Thin;


                    //TANK 3
                    ws.Cell("L3").Value = $@"TANK LEVEL 3";
                    ws.Range("L3:O3").Merge();
                    ws.Range("L3:O3").Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Range("L3:O3").Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Range("L3:O3").Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Range("L3:O3").Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Range("L3:O3").Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 12).Value = $@"BEG.";
                    ws.Cell(4, 12).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 12).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 12).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 12).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 12).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 13).Value = $@"CALIBRATION";
                    ws.Cell(4, 13).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 13).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 13).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 13).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 13).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 14).Value = $@"END";
                    ws.Cell(4, 14).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 14).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 14).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 14).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 14).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 15).Value = $@"CALIBRATION";
                    ws.Cell(4, 15).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 15).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 15).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 15).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 15).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell(3, 16).Value = $@"DELIVERED";
                    ws.Cell(3, 16).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(3, 16).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 16).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 16).Value = $@"TO TANK";
                    ws.Cell(4, 16).Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Cell(4, 16).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 16).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 16).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    ws.Cell(3, 17).Value = $@"TANK LEVEL VS. LITERS";
                    ws.Cell(3, 17).Style.Font.SetFontName("Arial").Font.SetFontSize(8);
                    ws.Cell(3, 17).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(3, 17).Style.Border.RightBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 17).Value = $@"OVER / (SHORT)";
                    ws.Cell(4, 17).Style.Font.SetFontName("Arial").Font.SetFontSize(8);
                    ws.Cell(4, 17).Style.Border.TopBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 17).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 17).Style.Border.LeftBorder = XLBorderStyleValues.Thin;
                    ws.Cell(4, 17).Style.Border.RightBorder = XLBorderStyleValues.Thin;

                    //Data
                    ws.Cell(5, 1).Value = dt.Rows;

                    //Total Footer
                    ws.Rows(36, 36).Style.Fill.BackgroundColor = XLColor.Black;
                    ws.Rows(36, 36).Style.Border.BottomBorder = XLBorderStyleValues.Thin;
                    ws.Cell("A37").Value = $@"TOTAL DELIVERED:";
                    ws.Cell("A37").Style.Font.SetFontName("Arial").Font.SetFontSize(10);
                    ws.Range("A37:B37").Merge();
                    ws.Cell("A37").Style.Fill.BackgroundColor = XLColor.Gray;
                 
                }
            }
            return ws;
        }



        public static IXLWorksheet DesignWorkSheetReport2(IXLWorksheet ws, ReportViewModel model, string DateRange)
        {
            DateTime now = DateTime.Now;
            var date = DateRange.Split('-');
            var startDate = Convert.ToDateTime(date[0].Trim().ToString());
            var endDate = Convert.ToDateTime(date[1].Trim().ToString());
            var col = 3;
            var colPerItem = 3;
            var startdefcol = 1;
            var row = 5;
            var rowPerItem = 5;
            decimal TotalKg = 0;
            decimal TotalKGPerStore = 0;
            //header
            ws.Columns(col - 2, col - 1).Style.Fill.BackgroundColor = XLColor.White;
            ws.Cell(1, 1).Value = "REPORT NO.2";
            ws.Cell(2, col - 2).Value = "DATE";
            ws.Cell(2, col - 1).Value = "TOTAL";
            ws.Cell(3, col - 1).Value = "KG";
            ws.Cell(2, col).Value = $@"STATIONS:";
            foreach (var item2 in model.BpList)
            {
                var whs = sql.GetData(query.GetReportWhs(item2.CardCode), sql.GetConnection("SAP")).AsEnumerable().Select(x => new
                {
                    WhsCode = x["WhsCode"].ToString(),
                    Store = x["U_Store"].ToString(),
                    TankNum = x["U_TankNum"].ToString(),
                    Serial = x["U_SerialNo"].ToString(),
                }).ToList();
                var StoreList = sql.GetData(query.GetStoreBySerial(item2.CardCode), sql.GetConnection("SAP")).AsEnumerable()
                    .Select(y => y["CardFName"]).FirstOrDefault().ToString();

                //Header Store
                ws.Cell(3, col).Value = StoreList.ToString();
                ws.Cell(3, col).Style.Fill.BackgroundColor = XLColor.Violet;

                var ReadingSum = sql.GetData(query.getSerialReading(item2.CardCode), sql.GetConnection("ICapWeb")).AsEnumerable()
                     .Select(y => y["Total"]).FirstOrDefault().ToString();

                var StoreCode = sql.GetData(query.getBPSerialNew(item2.CardCode), sql.GetConnection("ICapWeb")).AsEnumerable()
                 .Select(y => new { cardCode = y["CardCode"], readDate = y["ReadDate"], Total = y["Total"] }).ToList();

                foreach (var item in StoreCode)
                {
                    if (StoreCode.Count < 2)
                    {
                        ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Value = item.Total.ToString();
                        ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Style.NumberFormat.Format = "$ #,##0.00";
                        //var TotalKGPerStore1 = Convert.ToDecimal(string.Format("{0:F2}", item.Total.ToString()));
                        //ws.Cell(rowPerItem + 3, col).AddToNamed("SubHeader1").Value = Convert.ToDecimal(string.Format("{0:F2}", TotalKGPerStore1));
                        //ws.Cell(rowPerItem + 3, col).AddToNamed("SubHeader1").Style.Border.BottomBorder = XLBorderStyleValues.Double;
                    }
                    else if (StoreCode.Count > 3)
                    {
                        ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Value = item.Total.ToString();
                        ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Style.NumberFormat.Format = "$ #,##0.00";
                    }
                    else
                    {
                        var ReadDate = sql.GetData(query.getSerialReading(item.cardCode.ToString()), sql.GetConnection("ICapWeb")).AsEnumerable()
                        .Select(y => y["ReadDate"]).FirstOrDefault().ToString();

                        if (Convert.ToDateTime(item.readDate.ToString()) == Convert.ToDateTime(ReadDate.ToString()) && item.cardCode.ToString() == item2.CardCode.ToString())
                        {
                            ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Value = item.Total.ToString();
                            ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Style.NumberFormat.Format = "$ #,##0.00";
                            rowPerItem++;
                            //TotalKGPerStore = TotalKGPerStore + Convert.ToDecimal(string.Format("{0:F2}", item.Total.ToString()));
                            //ws.Cell(rowPerItem + 2, col).AddToNamed("SubHeader1").Value = Convert.ToDecimal(string.Format("{0:F2}", TotalKGPerStore));
                            //ws.Cell(rowPerItem + 2, col).AddToNamed("SubHeader1").Style.Border.BottomBorder = XLBorderStyleValues.Double;
                        }
                        else
                        {
                            ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Value = item.Total.ToString();
                            ws.Cell(rowPerItem, col).AddToNamed("SubHeader1").Style.NumberFormat.Format = "$ #,##0.00";
                            //TotalKGPerStore = TotalKGPerStore + Convert.ToDecimal(string.Format("{0:F2}", item.Total.ToString()));
                            //ws.Cell(rowPerItem + 2, col).AddToNamed("SubHeader1").Value = Convert.ToDecimal(string.Format("{0:F2}", TotalKGPerStore));
                            //ws.Cell(rowPerItem + 2, col).AddToNamed("SubHeader1").Style.Border.BottomBorder = XLBorderStyleValues.Double;
                        }
                    }
                    rowPerItem++;
                }
                col++;
                ws.Range(3, startdefcol, 3, startdefcol + 1).AddToNamed("SubHeader1");
                ws.Range(2, startdefcol, 2, col).AddToNamed("Header");
                ws.Range(1, startdefcol, 1, col + 1).Merge().AddToNamed("Titles");
                ws.Cell(3, col + 1).AddToNamed("Total");
            }
            var startcol = col;
            var gastank = sql.GetData(query.GetTotalReading(startDate, endDate), sql.GetConnection("ICapWeb")).AsEnumerable().
                   Select(y => new { TotalReading = y["Total"].ToString(), ReadDate = Convert.ToDateTime(y["ReadDate"].ToString()), }).ToList();

            //rows
            foreach (var rows in gastank)
            {
                var rowcolstart = startcol;
                ws.Cell(row, startdefcol).AddToNamed("SubHeader1").DataType = XLDataType.Number;
                ws.Cell(row, startdefcol + 1).AddToNamed("SubHeader1").DataType = XLDataType.Number;
                rowcolstart++;
                ws.Cell(row, startdefcol).AddToNamed("SubHeader1").Value = $@"{rows.ReadDate.Day}";
                ws.Cell(row, startdefcol + 1).AddToNamed("SubHeader1").Value = Convert.ToDecimal(string.Format("{0:00}", rows.TotalReading));
                TotalKg = TotalKg + Convert.ToDecimal(string.Format("{0:F2}", rows.TotalReading));
                row++;
            }
            //footer
            ws.Cell(row + 1, startdefcol).AddToNamed("SubHeader1").Value = "TOTAL:";
            ws.Cell(row + 1, startdefcol + 1).AddToNamed("SubHeader1").Value = Convert.ToDecimal(string.Format("{0:F2}", TotalKg));
            ws.Cell(row + 1, startdefcol + 1).AddToNamed("SubHeader1").Style.Border.BottomBorder = XLBorderStyleValues.Double;
            return ws;
        }

        public static IEnumerable<DateTime> EachDay(DateTime startDate, DateTime endDate)
        {
            for (var day = startDate.Date; day.Date <= endDate.Date; day = day.AddDays(1))
                yield return day;
        }
        #endregion
    }
}