using EM.Entities.Functions;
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
        Expression<Func<decimal, string, DateTime, DateTime?>> F_EMS_EQH_MOST_RECENT_STAT_CHG { get; }
        Expression<Func<decimal, DateTime, DateTime?>> F_WRAP_PKG_EQH_TERM_DATE { get; }
        Expression<Func<string, string, decimal?>> F_REGEXP_INSTR { get; }
        Expression<Func<decimal, decimal, string>> F_WRAP_PAYROLL_SITE_ID { get; }
        Expression<Func<long, decimal, decimal, string, DateTime, long, string, string>> F_WRAP_GET_FORFEITUREMETHOD { get; }
        Expression<Func<string, decimal?>> F_EMS_TO_NUMBER { get; }
    }
}
