using AutoServis.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoServis.Logging
{
    public interface ILoggerSerivce
    {
        void Log(LogType type,string message);
    }
}
