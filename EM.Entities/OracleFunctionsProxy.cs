using EM.Entities.Functions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities
{
    public class OracleFunctionsProxy : IOracleFunctions
    {
        public Expression<Func<string, string, string>> F_CONCAT { get; } = (first, second) => OracleFunctions.F_CONCAT(first, second);
        Expression<Func<decimal, string, string>> IOracleFunctions.F_TO_CHAR { get; } = (v, format) => OracleFunctions.F_TO_CHAR((int)v, format);
    }
}
