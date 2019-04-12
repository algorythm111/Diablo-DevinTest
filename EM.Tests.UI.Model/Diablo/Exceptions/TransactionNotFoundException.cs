using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Exceptions
{
    public class TransactionNotFoundException : EntityNotFoundException
    {
        public TransactionNotFoundException() : base() { }
        public TransactionNotFoundException(string message) : base(message) { }
        public TransactionNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
