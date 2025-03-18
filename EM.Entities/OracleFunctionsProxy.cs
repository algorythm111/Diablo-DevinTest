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
        public Expression<Func<decimal, string, DateTime, DateTime?>> F_EMS_EQH_MOST_RECENT_STAT_CHG { get; } = (eqhId, statusCode, asOfDate) => OracleFunctions.F_EMS_EQH_MOST_RECENT_STAT_CHG(eqhId, statusCode, asOfDate);
        public Expression<Func<decimal, DateTime, DateTime?>> F_WRAP_PKG_EQH_TERM_DATE { get; } = (eqhId, asOfDate) => OracleFunctions.F_WRAP_PKG_EQH_TERM_DATE(eqhId, asOfDate);
        public Expression<Func<decimal, string, string>> F_TO_CHAR { get; } = (v, format) => OracleFunctions.F_TO_CHAR(v, format);
        public Expression<Func<string, string, decimal?>> F_REGEXP_INSTR
        {
            get
            {
                return (source_string, search_pattern) => OracleFunctions.F_REGEXP_INSTR(source_string, search_pattern);
            }
        }
        public Expression<Func<decimal, decimal, string>> F_WRAP_PAYROLL_SITE_ID
        {
            get
            {
                return (inCompanyId, inEquityHolderId) => OracleFunctions.F_WRAP_PAYROLL_SITE_ID(inCompanyId, inEquityHolderId);
            }
        }

        public Expression<Func<long, decimal, decimal, string, DateTime, long, string, string>> F_WRAP_GET_FORFEITUREMETHOD
        {
            get
            {
                return (P_COMPANYID, INEXPGROUPID, INVESTINGYEARS, INAWARDTYPE, INASOFDATE, P_GRANTID, P_GRANTTABLE) =>
                    OracleFunctions.F_WRAP_GET_FORFEITUREMETHOD(P_COMPANYID, INEXPGROUPID, INVESTINGYEARS, INAWARDTYPE, INASOFDATE, P_GRANTID, P_GRANTTABLE);
            }
        }

        public Expression<Func<string, decimal?>> F_EMS_TO_NUMBER
        {
            get
            {
                return (in_str) => OracleFunctions.F_EMS_TO_NUMBER(in_str);
            }
        }
    }
}