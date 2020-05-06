using EM.BusinessLogic.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IContactInfoRepository
    {
        ContactInfo GetContactInfo(decimal? contactInfoId);
    }
}
