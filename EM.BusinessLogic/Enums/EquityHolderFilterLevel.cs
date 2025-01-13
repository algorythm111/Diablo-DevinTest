using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Enums
{
    public enum EquityHolderFilterLevel
    {
        Default = 0,
        RsEvents = 1,
        Exercise = 2,
        SecurityTransaction = 3,
        PIU = 4,
        Seedcapital = 5,
        OptionGrant = 6,
        Warrants = 7,
        Div = 8,
        Deu = 9,
        Transfers = 10,
        Enrollments = 11,
        Disposition = 12,
        Salary = 13
    }
}
