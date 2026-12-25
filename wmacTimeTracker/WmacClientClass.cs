//using System;
//using System.Collections.Generic;
//using System.Xml.Linq;
//using System.IO;
//using System.Threading;
//using System.Data.SqlClient;
//using System.Security.Cryptography;
//using Microsoft.Win32;
//using System.Text;
//using System.Runtime.InteropServices;
//using System.Diagnostics;
//using System.Windows.Forms;
//using System.Reflection;

//namespace wmacTimeTracker
//{
//    class WmacClientClass
//    {
//        internal enum WmacClientStateEnum { Started, Closed }
//        internal static WmacClientStateEnum State;
//        internal static readonly string CachedMenuFilename = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\wmac\\Configs\\Personal\\utgwcg";
//        internal static readonly string ProgramName = "wmacTimeTracker";
//        internal static readonly string[] args = Environment.GetCommandLineArgs();
//        internal static readonly int DBReopenAttempts = 6;
//        internal enum AuthorizationLevelEnum { NoAttemptMade, ServerUnavailableNoCachedMenu, ProblemsQueryingServer, NotAuthorized, Authorized }
//        internal static AuthorizationLevelEnum AuthorizationLevel;
//        internal static int WindowsProcessID;
//        internal static string UserKey = "0048d6f7-6102-4b7b-90bf-e5ebacb14727";
//        internal static string UserFname, UserLname, ClientName;
//        internal static string BackupLoggingLocation = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location);
//        static string DBUser, DBPassword;
//        static int Port = 1433;
//        internal readonly static string CommonConfigDir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + "\\wmac\\Configs\\Common";
//        static LinkedList<MessageClass> Messages = new LinkedList<MessageClass>();
//        internal static List<string> ProblemsQueryingServer = new List<string>();
//        static AutoResetEvent MessageAdded = new AutoResetEvent(false);
//        static AutoResetEvent AddOrSwapLock = new AutoResetEvent(true);
//        internal static SqlConnection DB;
//        internal static UserClass User = null;
//        internal static bool EncryptSQLConnection = true;
//        internal static AutoResetEvent Done = new AutoResetEvent(false);

//        private static void StartMessagingThread()
//        {
//            Thread Thread1 = new Thread(SendMessages);
//            Thread1.Start();
//        }

//        internal static void AddMessage(string Message)
//        {
//            MessageClass MessageObj = new MessageClass(Message);
//            AddOrSwapLock.WaitOne();
//            Messages.AddLast(MessageObj);
//            AddOrSwapLock.Set();
//            MessageAdded.Set();
//        }

//        static void SendMessages()
//        {
//            while (State == WmacClientStateEnum.Started || Messages.Count > 0)
//            {
//                if (MessageAdded.WaitOne(1) || Messages.Count > 0)
//                {
//                    LinkedList<MessageClass> NewMessages = new LinkedList<MessageClass>();
//                    LinkedList<MessageClass> OldMessages = Messages;
//                    AddOrSwapLock.WaitOne();
//                    Messages = NewMessages;
//                    AddOrSwapLock.Set();
//                    bool MessagesSaved = false;

//                    if (!MessagesSaved)
//                    {
//                        try
//                        {
//                            SaveMessagesToFile(OldMessages);
//                        }
//                        catch (Exception ex)
//                        {
//                            AddMessage("Error calling SaveMessagesToFile: " + ex.Message);
//                        }
//                    }
//                }
//            }

//            Done.Set();
//        }

//        private static void SaveMessagesToFile(LinkedList<MessageClass> OldMessages)
//        {
//            string Dir, Filename;

//            if (BackupLoggingLocation != null && BackupLoggingLocation.Length > 0)
//            {
//                Dir = BackupLoggingLocation + "\\Messages";
//                Filename = Dir + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + " " + ProgramName + " " + Environment.UserName + " " + WindowsProcessID.ToString("F0") + ".txt";
//            }
//            else
//            {
//                Dir = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\wmac\Logs";
//                Filename = Dir + "\\" + DateTime.Now.ToString("yyyy-MM-dd") + " " + ProgramName + " " + WindowsProcessID.ToString("F0") + ".txt";
//            }

//            if (!Directory.Exists(Dir))
//            {
//                Directory.CreateDirectory(Dir);
//            }

//            StreamWriter Writer = new StreamWriter(Filename, true);
//            foreach (MessageClass Message in OldMessages)
//            {
//                Message.WriteToFile(Writer);
//            }

//            Writer.Close();

//            try
//            {
//                DeleteOldFiles(Dir);
//            }
//            catch (Exception ex)
//            {
//                AddMessage("Error calling DeleteOldFiles: " + ex.Message);
//            }
//        }

//        private static void DeleteOldFiles(string Dir)
//        {
//            DirectoryInfo DI = new DirectoryInfo(Dir);
//            FileInfo[] FIs = DI.GetFiles();
//            foreach (FileInfo FI in FIs)
//            {
//                if (DateTime.Now - FI.LastWriteTime > TimeSpan.FromDays(7 * 6))
//                {
//                    try
//                    {
//                        File.Delete(FI.FullName);
//                    }
//                    catch (Exception ex)
//                    {
//                        AddMessage("Error calling File.Delete: " + ex.Message);
//                    }
//                }
//            }
//        }

//        private static void LoadUser()
//        {
//            if (DB != null && UserKey != string.Empty)
//            {
//                User = UserClass.GetForUserKey(UserKey);
//            }
//        }

//        static bool OpenDB()
//        {
//            bool Retry = true;
//            while (Retry)
//            {
//                string ConnectionString = BuildConnectionString();
//                try
//                {
//                    DB = new SqlConnection(ConnectionString);
//                    DB.Open();
//                    AddMessage("Connection to database " + args[2] + " on server " + args[1] + " successfully opened");
//                    return true;
//                }
//                catch (Exception ex)
//                {
//                    if (ex.Message.Contains("does not support encryption"))
//                    {
//                        EncryptSQLConnection = false;
//                    }
//                    else
//                    {
//                        DialogResult Result = MessageBox.Show("Error opening connection to database " + args[2] + " on server " + args[1] + ": " + ex.Message, "Error Connecting to Database", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
//                        AddMessage("Error opening connection to database " + args[2] + " on server " + args[1] + ": " + ex.Message);
//                        if (Result == DialogResult.Cancel)
//                        {
//                            Retry = false;
//                            State = WmacClientStateEnum.Closed;
//                        }
//                        DB = null;
//                    }
//                }
//            }
//            return false;
//        }

//        public static string BuildConnectionString()
//        {
//            LinkedList<string> Parts = new LinkedList<string>();
//            if (Port != 1433)
//            {
//                Parts.AddLast("Data Source=" + args[1] + "," + Port.ToString("F0"));
//            }
//            else
//            {
//                Parts.AddLast("Data Source=" + args[1]);
//            }

//            Parts.AddLast("Initial Catalog=" + args[2]);
//            // TODO wmaccuish: p1 Create option for Windows or SQL authentication for database access
//            Parts.AddLast("Integrated Security = SSPI");
//            //Parts.AddLast("User ID=" + DBUser);
//            //Parts.AddLast("Password=" + DBPassword);
//            Parts.AddLast("MultipleActiveResultSets=True");
//            Parts.AddLast("Application Name=" + ProgramName + ".exe");
//            if (EncryptSQLConnection)
//            {
//                Parts.AddLast("Encrypt=true");
//                Parts.AddLast("TrustServerCertificate=true");
//            }
//            return string.Join("; ", Parts);
//        }

//        private static string UserFnameLname()
//        {
//            return UserFname + " " + UserLname;
//        }

//        static string NullsToSpaces(string StrIn)
//        {
//            StringBuilder Builder = new StringBuilder(StrIn);
//            for (int i = 0; i < Builder.Length; i++)
//            {
//                if (Builder[i] == 0)
//                {
//                    Builder[i] = ' ';
//                }
//            }

//            return Builder.ToString();
//        }

//        internal static bool OKToRunAndDatabaseOpened()
//        {
//            bool RV = true;

//            if (RV)
//            {
//                try
//                {
//                    StartMessagingThread();
//                }
//                catch (Exception ex)
//                {
//                    AddMessage("Error calling StartMessagingThread: " + ex.Message);
//                }
//            }

//            if (RV && !OpenDB())
//            {
//                RV = false;
//            }

//            if (RV)
//            {
//                LoadUser();
//            }

//            if (!RV)
//            {
//                State = WmacClientStateEnum.Closed;
//                Done.Set();
//            }

//            return RV;
//        }

//        private static void ReopenIfClosed(string Message, SqlCommand Command)
//        {
//            if (Message.Contains("state is closed")
//                || Message.Contains("connection is not usable")
//                || Message.Contains("connection is broken"))
//            {
//                AddMessage("Reopening DB");
//                OpenDB();
//                Command.Connection = DB;
//            }
//        }
//    }
//}
