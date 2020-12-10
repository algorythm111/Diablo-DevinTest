using EM.Entities.Functions;
using EM.NCalc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities
{
    public interface IOracleFunctions
    {
        Expression<Func<string, string, string>> F_CONCAT { get; }
        Expression<Func<decimal, string, string>> F_TO_CHAR { get; }
    }
}
