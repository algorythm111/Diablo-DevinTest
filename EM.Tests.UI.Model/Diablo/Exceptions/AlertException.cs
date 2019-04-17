using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Exceptions
{
    public class AlertException : Exception
    {
        public AlertException() : base() { }
        public AlertException(string message) : base(message) { }
    }
}
