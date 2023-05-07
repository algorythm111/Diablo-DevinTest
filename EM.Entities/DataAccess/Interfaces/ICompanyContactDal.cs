using EM.Entities.CompanyContacts;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ICompanyContactDal
    {
        Expression<Func<COMPANY_CONTACT, bool>> IsLinkedToPackageEnvelope();
    }
}
