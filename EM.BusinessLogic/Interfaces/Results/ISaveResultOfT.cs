using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveResultOfT<T> : ISaveResult
    {
        T Value { get; set; }
    }
}
