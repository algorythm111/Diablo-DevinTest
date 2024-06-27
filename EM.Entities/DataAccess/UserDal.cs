using System;
using System.Linq.Expressions;
using EM.DTO.Companies;
using EM.DTO.Users;
using EM.Entities.Companies;
using EM.Entities.Equityholders;
using EM.Entities.Users;

namespace EM.Entities.DataAccess
{
    public class UserDal
    {
        public static Expression<Func<BS__EMS_ROLE, RoleDTO>> RoleSelector = x => new RoleDTO()
        {
            Id = (int?)x.ROLEID ?? 0,
            Name = x.ROLENAME,
            Active = x.ACTIVE.ToUpper().Equals("Y"),
            CompanyRequired = x.COMPANYREQUIRED.ToUpper().Equals("Y"),
            ParentRoleId = (int?)x.PARENTROLEID ?? 0,
            ProxyCompanyRequired = x.PROXYCOMPANYREQUIRED.ToUpper().Equals("Y"),
            ProxyEquityHolderRequired = x.PROXYEQUITYHOLDERIDREQUIRED.ToUpper().Equals("Y"),
            StandardRole = x.STANDARDROLE.ToUpper().Equals("Y"),
        };

        public static Expression<Func<BS__EMS_COMPANY, BasicCompanyDTO>> CompanySelector = x => new BasicCompanyDTO()
        {
            Id = (int?)x.COMPANYID ?? 0,
            CompanyName = x.COMPANYNAME,
            ClientCompanyId = x.CLIENTCOMPANYID,
        };

        public static Expression<Func<EMS_EQUITYHOLDER, ProxyEquityHolderDTO>> EquityHolderSelector = x => new ProxyEquityHolderDTO()
        {
            Id = (int?)x.EQUITYHOLDERID ?? 0,
            FirstName = x.FIRSTNAME,
            LastName = x.LASTNAME,
            EquityHolderCode = x.EQUITYHOLDERCODE,
        };
    }
}
