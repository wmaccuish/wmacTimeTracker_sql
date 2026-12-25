using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Reflection;
using System.Web;

namespace wmacTimeTracker
{
    public class MessageClass
    {
        internal DateTime MessageDateTime;
        internal string Delimiter;
        internal string Message;

        internal MessageClass(string Message)
        {
            MessageDateTime = DateTime.Now;
            Delimiter = "|";
            this.Message = Message;
        }

        public override string ToString()
        {
            List<string> Columns = new List<string>();
            Columns.Add(MessageDateTime.ToString("yyyy-MM-dd HH:mm:ss.fff"));
            Columns.Add(Delimiter);
            Columns.Add(Message);
            return string.Join("\t", Columns);
        }
    }

    public class Messages
    {
        private static readonly Assembly EntryAssembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
        static readonly string ExeName = Path.GetFileNameWithoutExtension(EntryAssembly.Location);
        internal static string LoggingLocation = Path.Combine(
            Path.GetDirectoryName(EntryAssembly.Location) ?? AppDomain.CurrentDomain.BaseDirectory, "Logs");
        static LinkedList<MessageClass> MessagesLL = new LinkedList<MessageClass>();
        static readonly Encoding UTF8 = Encoding.UTF8;
        static AutoResetEvent ListSwapLock = new AutoResetEvent(true);
        static AutoResetEvent HaveAMessage = new AutoResetEvent(false);
        static bool Done = false;
        internal static DateTime Started = DateTime.Now, LastCheckForFilesToDelete = DateTime.MinValue;

        static Messages()
        {
            MessagesLL.AddLast(new MessageClass("Load|||Messaging started"));
            MessagesLL.AddLast(new MessageClass("Load|||Machine: " + Environment.MachineName + ", UserName: " + Environment.UserName));
            Thread Thread1 = new Thread(MessagesToFile);
            Thread1.IsBackground = true;
            Thread1.Start();
            Thread Thread2 = new Thread(DeleteOldLogFiles);
            Thread2.IsBackground = true;
            Thread2.Start();
        }

        public static void MessagesToFile()
        {
            while (!Done)
            {
                if (!Directory.Exists(LoggingLocation))
                {
                    Directory.CreateDirectory(LoggingLocation);
                }

                if (HaveAMessage.WaitOne(1) || MessagesLL.Count > 0)
                {
                    try
                    {
                        LinkedList<MessageClass> Messages = MessagesLL;
                        LinkedList<MessageClass> NewMessages = new LinkedList<MessageClass>();
                        ListSwapLock.WaitOne();
                        MessagesLL = NewMessages;
                        ListSwapLock.Set();
                        string Filename = Path.Combine(LoggingLocation, DateTime.Now.ToString("yyyy-MM-dd") + " " + ExeName + " " + Environment.UserName + " " + Process.GetCurrentProcess().Id.ToString("F0") + " Log.txt");

                        if (!File.Exists(Filename))
                        {
                            Messages.AddFirst(new MessageClass("Load|||Up since " + Started.ToString("yyyy-MM-dd h:mm:ss tt") + "--" + (DateTime.Now - Started).ToString("d\\.h\\:mm\\:ss") + " ago"));
                        }

                        FileStream Stream = null;
                        try
                        {
                            Stream = new FileStream(Filename, FileMode.Append);
                            {
                                foreach (MessageClass Message in Messages)
                                {
                                    byte[] Bytes = UTF8.GetBytes(Message.ToString() + Environment.NewLine);
                                    Stream.Write(Bytes, 0, Bytes.Length);
                                }
                            }
                            Stream.Close();
                            Stream = null;
                        }
                        catch (Exception ex)
                        {
                            MessagesLL.AddLast(new MessageClass("Error appending messages to file in MessagesToFile: " + ex.ToString()));
                        }
                        if (Stream != null)
                        {
                            Stream.Dispose();
                            Stream = null;
                        }
                    }
                    catch (Exception ex)
                    {
                        MessagesLL.AddLast(new MessageClass("Error in LinkedList<MessageClass> Messages = MessagesLL block: " + ex.ToString()));
                    }
                }
            }
        }

        static void DeleteOldLogFiles()
        {
            while (!Done)
            {
                if (DateTime.Now - LastCheckForFilesToDelete > TimeSpan.FromHours(1))
                {
                    if (Directory.Exists(LoggingLocation))
                    {
                        DirectoryInfo DI = new DirectoryInfo(LoggingLocation);
                        FileInfo[] FIs = DI.GetFiles();
                        foreach (FileInfo FI in FIs)
                            if (FI.LastWriteTime < DateTime.Now.AddDays(-7))
                                File.Delete(FI.FullName);
                        LastCheckForFilesToDelete = DateTime.Now;
                    }
                }
                else
                {
                    Thread.Sleep(100);
                }
            }
        }

        public static void Add(string Message)
        {
            ListSwapLock.WaitOne();
            MessagesLL.AddLast(new MessageClass(Message));
            ListSwapLock.Set();
            HaveAMessage.Set();
        }

        public static void Dispose()
        {
            MessagesLL.AddLast(new MessageClass("Disposing messaging thread"));
            Thread.Sleep(100);
            Done = true;
        }
    }
}
