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
            Property(c => c.ID)
                .HasPrecision(38, 0);
            Property(c => c.COMPANYID)
                .HasPrecision(38, 0);
            Property(c => c.CONTACTINFOID)
                .HasPrecision(38, 0);
            Property(c => c.EQUITYHOLDERID)
                .HasPrecision(38, 0);
            Property(c => c.JOBTITLELOOKUPVALUEID)
                .HasPrecision(38, 0);
            Property(c => c.RecipientAuthType).HasColumnName("DOCUMENTRECIPIENTAUTHID");

            this.HasOptional(c => c.JobTitleLookupValue)
                .WithMany()
                .HasForeignKey(c => c.JOBTITLELOOKUPVALUEID);

            this.HasMany(c => c.DistributionGroups)
                .WithRequired(dg => dg.CompanyContact)
                .HasForeignKey(dg => dg.COMPANYCONTACTID);

            this.HasRequired(c => c.Company)
                .WithMany(c => c.COMPANY_CONTACTS)
                .HasForeignKey(c => c.COMPANYID);

            HasOptional(c => c.EquityHolder)
                .WithMany()
                .HasForeignKey(c => c.EQUITYHOLDERID);

            HasOptional(c => c.ContactInfo)
                .WithMany()
                .HasForeignKey(c => c.CONTACTINFOID);

            HasMany(e => e.EQUITYHOLDER_COMPANY_CONTACTS)
                .WithRequired(m => m.COMPANY_CONTACT)
                .HasForeignKey(m => m.COMPANYCONTACTID)
                .WillCascadeOnDelete();
        }
    }
}
