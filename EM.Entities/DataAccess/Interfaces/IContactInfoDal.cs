using EM.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface IContactInfoDal
    {
        Expression<Func<BS__EMS_CONTACT_INFO, string>> DisplayNameSelector();
    }
}
