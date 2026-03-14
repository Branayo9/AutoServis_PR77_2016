using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Logging
{
    public class LoggerService : ILoggerSerivce
    {
        //private const string FilePath = "Data/logs.txt";
        private readonly string FilePath = Path.Combine(Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName, "Data", "logs.txt");

        public void Log(LogType type, string message)
        {
            string logLine = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}[{type.ToString().ToUpper()}]{message}" ;
            File.AppendAllText(FilePath, logLine + Environment.NewLine);
        }
    }
}
