using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.SqlClient;

namespace wmacTimeTracker
{
    public class wmacTimeTrackerReport : Object
    {
        public string CLIENT_NAME { get; set; }
        public DateTime ACTIVITY_DATE { get; set; }
        public double DURATION { get; set; }
        public string NOTE_TEXT { get; set; }
        public string Account { get; set; }
        public string ResultName { get; set; }
        public string ActionName { get; set; }

        wmacTimeTrackerReport(SqlDataReader Reader)
        {
            CLIENT_NAME = Reader["CLIENT_NAME"].ToString().Trim();
            ACTIVITY_DATE = Convert.ToDateTime(Reader["ACTIVITY_DATE"]);
            DURATION = Convert.ToDouble(Reader["DURATION"]);
            NOTE_TEXT = Reader["NOTE_TEXT"].ToString().Trim();
            Account = Reader["Account"].ToString().Trim();
            ResultName = Reader["ResultName"].ToString().Trim();
            ActionName = Reader["ActionName"].ToString().Trim();
        }

        internal static LinkedList<wmacTimeTrackerReport> GetAllAsLinkedList()
        {
            LinkedList<wmacTimeTrackerReport> wmacTimeTrackerReport = new LinkedList<wmacTimeTrackerReport>();
            StringBuilder Builder = new StringBuilder();
            Builder.AppendLine($@"
                SELECT
                    ISNULL(c.[CLIENT_NAME], '') AS CLIENT_NAME,
                    ISNULL(MAX(a.[ACTIVITY_DATE]), GETDATE()) AS ACTIVITY_DATE,
                    ISNULL(a.[DURATION], 0) AS DURATION,
                    ISNULL(n.[NOTE_TEXT],'Start time tracking.') AS NOTE_TEXT,
	                ISNULL(TRIM(dt.[LNAME]) + ', ' + TRIM(dt.[FNAME]), '') AS Account,
                    ISNULL(r.[RESULT_NAME], '') AS ResultName,
                    ISNULL(ac.[ACTION_NAME], '') AS ActionName
                FROM [dbo].[ACTIVITY] a WITH(NOLOCK)
                JOIN [dbo].[DEBT] d WITH(NOLOCK) ON a.[DEBT_KEY] = d.[DEBT_KEY]
                JOIN [dbo].[DEBTOR] dt WITH(NOLOCK) ON a.[DEBTOR_KEY] = dt.[DEBTOR_KEY]
                JOIN [dbo].[CLIENT] c WITH(NOLOCK) ON d.[CLIENT_KEY] = c.[CLIENT_KEY]
                JOIN [dbo].[NOTE] n WITH(NOLOCK) ON 
	                n.[NOTE_DATE] = a.[ACTIVITY_DATE] AND 
	                n.[DEBT_KEY] = d.[DEBT_KEY] AND 
	                n.[USER_KEY] = a.[USER_KEY]
                JOIN [dbo].[RESULT_CODE] r WITH(NOLOCK) ON r.[RESULT_CODE] = a.[RESULT_CODE]
                JOIN [dbo].[ACTION_CODE] ac WITH(NOLOCK) ON ac.[ACTION_CODE] = a.[ACTION_CODE]
                --WHERE a.[USER_KEY] = @USER_KEY
                WHERE a.[USER_KEY] = {WebClientClass.UserKey}
                GROUP BY 
                    c.[CLIENT_NAME], 
                    a.[ACTIVITY_DATE], 
                    a.[DURATION], 
                    n.[NOTE_TEXT],
                    a.[RESULT_CODE], 
                    a.[ACTION_CODE],
                    r.[RESULT_NAME], 
                    ac.[ACTION_NAME], 
                    dt.[LNAME], 
                    dt.[FNAME]
                ORDER BY a.[ACTIVITY_DATE] DESC");
            string SQL = Builder.ToString();
            SqlCommand Command = new SqlCommand(SQL, WebClientClass.DB);
            Command.Parameters.AddWithValue("@USER_KEY", WebClientClass.UserKey);
            SqlDataReader Reader = null;
            try
            {
                Reader = Command.ExecuteReader();
            }
            catch (Exception ex)
            {
                WebClientClass.AddMessage("Error calling ExecuteReader in wmacTimeTrackerReport.GetAllAsLinkedList: " + ex.Message);
            }
            if (Reader != null)
            {
                while (Reader.Read())
                {
                    wmacTimeTrackerReport timeEntry = new wmacTimeTrackerReport(Reader);
                    wmacTimeTrackerReport.AddLast(timeEntry);
                }
                Reader.Close();
            }
            return wmacTimeTrackerReport;
        }

        internal object IndexedField(int i)
        {
            switch (i)
            {
                case 0:
                    return CLIENT_NAME;
                case 1:
                    return ACTIVITY_DATE;
                case 2:
                    return DURATION;
                case 3:
                    return NOTE_TEXT;
                case 4:
                    return Account;
                case 5:
                    return ResultName;
                case 6:
                    return ActionName;
                default:
                    return null;
            }
        }

        internal static void AddExcelHeaders(OfficeOpenXml.ExcelWorksheet Worksheet, ref int RowNum)
        {
            int ColNum = 1;
            foreach (string Header in new string[] { "CLIENT_NAME", "ACTIVITY_DATE", "DURATION", "NOTE_TEXT", "Account", "ResultName", "ActionName" })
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
            Worksheet.Cells[RowNum, ColNum++].Value = CLIENT_NAME;  // CLIENT_NAME
            Worksheet.Cells[RowNum, ColNum++].Value = ACTIVITY_DATE;  // ACTIVITY_DATE
            Worksheet.Cells[RowNum, ColNum++].Value = DURATION;   // DURATION
            Worksheet.Cells[RowNum, ColNum++].Value = NOTE_TEXT;  // NOTE_TEXT
            Worksheet.Cells[RowNum, ColNum++].Value = Account;  // Account
            Worksheet.Cells[RowNum, ColNum++].Value = ResultName;   // ResultName
            Worksheet.Cells[RowNum, ColNum++].Value = ActionName;   // ActionName
        }
    }
}
