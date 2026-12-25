using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace wmacTimeTracker
{
    public class TimeEntry : object
    {
        internal const string EntryDateExcelNumberFormat = "yyyy-mm-dd";
        internal const string DurationExcelNumberFormat = "[h]:mm:ss";

        public string ClientName { get; set; }
        public string ProjectName { get; set; }
        public string ContactName { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal Duration { get; set; }
        public string Entry { get; set; }
        public bool Billable { get; set; }

        public TimeEntry()
        {

        }

        internal static List<TimeEntry> GetAllAsList(string AspNetUserGuid)
        {
            using (var dal = new DataAccessLayer())
            {
                return dal.GetTimeEntryReportByUserGuidAsync(AspNetUserGuid);
            }
        }

        internal object IndexedField(int i)
        {
            switch (i)
            {
                case 0:
                    return ClientName;
                case 1:
                    return ProjectName;
                case 2:
                    return ContactName;
                case 3:
                    return EntryDate;
                case 4:
                    return Duration;
                case 5:
                    return Entry;
                case 6:
                    return Billable;
                default:
                    return null;
            }
        }

        internal static double DurationToExcelDays(decimal durationHours)
        {
            return (double)(durationHours / 24m);
        }

        internal static void AddExcelHeaders(OfficeOpenXml.ExcelWorksheet Worksheet, ref int RowNum)
        {
            int ColNum = 1;
            foreach (string Header in new string[] { "Client Name", "Project Name", "Contact Name", "Entry Date", "Duration", "Entry", "Billable" })
            {
                Worksheet.Cells[RowNum, ColNum].Value = Header;
                ColNum++;
            }
            Worksheet.Cells[1, 1, RowNum, ColNum - 1].Style.Font.Bold = true;
            Worksheet.Cells[1, 1, RowNum, ColNum - 1].Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
            RowNum++;
            Worksheet.View.FreezePanes(RowNum, 1);
        }

        internal void ToExcelRow(OfficeOpenXml.ExcelWorksheet Worksheet, int RowNum)
        {
            int ColNum = 1;
            Worksheet.Cells[RowNum, ColNum++].Value = ClientName;
            Worksheet.Cells[RowNum, ColNum++].Value = ProjectName;
            Worksheet.Cells[RowNum, ColNum++].Value = ContactName;
            var entryDateCell = Worksheet.Cells[RowNum, ColNum++];
            entryDateCell.Value = EntryDate;
            entryDateCell.Style.Numberformat.Format = EntryDateExcelNumberFormat;
            var durationCell = Worksheet.Cells[RowNum, ColNum++];
            durationCell.Value = DurationToExcelDays(Duration);
            durationCell.Style.Numberformat.Format = DurationExcelNumberFormat;
            Worksheet.Cells[RowNum, ColNum++].Value = Entry;
            Worksheet.Cells[RowNum, ColNum++].Value = Billable;
        }
    }
}
