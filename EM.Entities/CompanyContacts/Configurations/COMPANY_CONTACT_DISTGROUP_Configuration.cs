using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.CompanyContacts.Configurations
{
    public class COMPANY_CONTACT_DISTGROUP_Configuration : EntityTypeConfiguration<COMPANY_CONTACT_DISTGROUP>
    {
        public COMPANY_CONTACT_DISTGROUP_Configuration()
        {
            Property(dg => dg.Id)
                .HasPrecision(38, 0);
            Property(dg => dg.CompanyContactId)
                .HasPrecision(38, 0);
            Property(dg => dg.DistGroupLookupValueId)
                .HasPrecision(38, 0);
        }
    }
}
