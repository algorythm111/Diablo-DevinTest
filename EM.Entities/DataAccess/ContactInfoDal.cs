using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Functions;
using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess
{
    public class ContactInfoDal : IContactInfoDal
    {
        public Expression<Func<BS__EMS_CONTACT_INFO, string>> DisplayNameSelector()
        {
            return x => OracleFunctions.F_CONCAT(x.LASTNAME, OracleFunctions.F_CONCAT(", ", x.FIRSTNAME));
        }
    }
}
