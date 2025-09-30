using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Sistemsko_projekat1
{
   public class Logger
   {
        private static readonly object _lock = new object();
        private static readonly string logFile = "server.log";

        public static void Info(string message)
        {
            WriteLog("Info ", message);
        }

        public static void Error(string message)
        {
            WriteLog("Error ", message);
        }

        private static void WriteLog(string level,string message)
        {
            var logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} [{level}] {message}";
            lock(_lock)
            {
                Console.WriteLine(logEntry);
                File.AppendAllText(logFile, logEntry + Environment.NewLine);
            }
        }
   }
    
}
