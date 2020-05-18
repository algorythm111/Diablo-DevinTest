using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CompanyContacts
{
    public abstract class UpdateCompanyContact : CreateCompanyContact
    {
        public int Id { get; set; }
    }
}
