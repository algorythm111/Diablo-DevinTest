using EM.BusinessLogic.CompanyContacts.Queries;
using EM.BusinessLogic.Documents.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public class CompanyContactRecipientQuery : PackageRecipientQuery
    {
        public CompanyContactQuery CompanyContactQuery { get; set; }
    }
}
