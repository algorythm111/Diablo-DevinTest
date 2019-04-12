using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_COMPANY_BILLING_EVENT_Configuration : EntityTypeConfiguration<EASIMGT_COMPANY_BILLING_EVENT>
    {
        public EASIMGT_COMPANY_BILLING_EVENT_Configuration()
        {
            
                Property(e => e.COMPANYBILLINGEVENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SUBSCRIPTIONFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.SETUPFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.PROFSERVICESFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.PARTICIPANTCOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
