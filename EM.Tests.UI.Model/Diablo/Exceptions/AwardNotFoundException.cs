using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Exceptions
{
    public class AwardNotFoundException : EntityNotFoundException
    {
        public AwardNotFoundException() : base() { }
        public AwardNotFoundException(string message) : base(message) { }
        public AwardNotFoundException(string message, Exception inner) : base(message, inner) { }
    }
}
