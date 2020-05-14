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
            Property(dg => dg.ID)
                .HasPrecision(38, 0);
            Property(dg => dg.COMPANYCONTACTID)
                .HasPrecision(38, 0);
            Property(dg => dg.DISTGROUPLOOKUPVALUEID)
                .HasPrecision(38, 0);

            this.HasRequired(dg => dg.CompanyContact)
                .WithMany(c => c.DistributionGroups)
                .HasForeignKey(dg => dg.COMPANYCONTACTID);

            this.HasRequired(dg => dg.DistGroupLookupValue)
                .WithMany(v => v.COMPANY_CONTACT_DISTGROUPS)
                .HasForeignKey(dg => dg.DISTGROUPLOOKUPVALUEID);

        }
    }
}
