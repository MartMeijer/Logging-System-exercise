using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging_System
{
    internal interface ILoggable
    {
        int ID { get; }
        DateTime Created { get; }
        string GetLogMessage();

    }
}
