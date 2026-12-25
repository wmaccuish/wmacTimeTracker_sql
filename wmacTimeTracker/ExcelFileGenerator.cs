using System;
using System.Windows.Forms;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using OfficeOpenXml;
using System.IO;
using wmacTimeTracker;
using wmacTimeTracker.Models;

namespace wmacTimeTracker
{
    class ExcelFileGenerator
    {
        internal ExcelFileGenerator(string AspNetUserGuid)
        {
            try
            {
                string Filename = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "TimeEntry_" + DateTime.Now.ToString("yyyyMMdd_HHmmssfff") + ".xlsx");
                ExcelPackage Excel = new ExcelPackage(new FileInfo(Filename));

                try
                {
                    List<TimeEntry> TimeEntryList = TimeEntry.GetAllAsList(AspNetUserGuid);
                    BuildWorksheet1(Excel, TimeEntryList);
                }
                catch (Exception ex)
                {
                    Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling ExcelFileGenerator.BuildWorksheet1: " + ex.Message);
                }
                try
                {
                    Excel.Save();
                    _ = MessageBox.Show($@"File {Filename} saved");
                    Messages.Add($@"Info|{Environment.MachineName}|{Environment.UserName}|File {Filename} saved");
                }
                catch (Exception ex)
                {
                    _ = MessageBox.Show($@"Error calling ExcelFileGenerator.Excel.Save(): {Filename}: {ex.Message}");
                    Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling ExcelFileGenerator.Excel.Save(): {Filename}: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                _ = MessageBox.Show($@"Error calling ExcelFileGenerator.ExcelFileGenerator(): {ex.Message}");
                Messages.Add($@"Error|{Environment.MachineName}|{Environment.UserName}|Error calling ExcelFileGenerator.ExcelFileGenerator(): {ex.Message}");
            }
        }

        private void BuildWorksheet1(ExcelPackage Excel, List<TimeEntry> TimeEntryList)
        {
            ExcelWorksheet Worksheet = Excel.Workbook.Worksheets.Add("Sheet1");
            int RowNum = 1;
            TimeEntry.AddExcelHeaders(Worksheet, ref RowNum);

            foreach (TimeEntry timeEntry in TimeEntryList)
            {
                timeEntry.ToExcelRow(Worksheet, RowNum);
                RowNum++;
            }
        }
    }
}
