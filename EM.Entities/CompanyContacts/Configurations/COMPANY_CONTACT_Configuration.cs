using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.CompanyContacts.Configurations
{
    public class COMPANY_CONTACT_Configuration : EntityTypeConfiguration<COMPANY_CONTACT>
    {
        public COMPANY_CONTACT_Configuration()
        {
            Property(c => c.Id)
                .HasPrecision(38, 0);
            Property(c => c.CompanyId)
                .HasPrecision(38, 0);
            Property(c => c.ContactInfoId)
                .HasPrecision(38, 0);
            Property(c => c.EquityHolderId)
                .HasPrecision(38, 0);

            this.HasMany(c => c.DistributionGroups)
                .WithRequired(dg => dg.CompanyContact)
                .HasForeignKey(dg => dg.CompanyContactId);
        }
    }
}
