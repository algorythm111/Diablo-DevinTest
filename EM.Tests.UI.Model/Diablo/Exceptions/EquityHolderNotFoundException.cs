using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Exceptions
{
    public class EquityHolderNotFoundException : EntityNotFoundException
    {
        public EquityHolderNotFoundException() : base() { }
        public EquityHolderNotFoundException(string message) : base(message) { }
        public EquityHolderNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
