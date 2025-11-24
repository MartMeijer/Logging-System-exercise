using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logging_System
{
    public interface IMovable
    {
        void GoLeft();
        void GoRight();
        void GoForward();
        void GoBackward();

    }
}
