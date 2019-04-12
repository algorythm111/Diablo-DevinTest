using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_COMPANY_BROKER_FEE_Configuration : EntityTypeConfiguration<EMS_COMPANY_BROKER_FEE>
    {
        public EMS_COMPANY_BROKER_FEE_Configuration()
        {
            
                Property(e => e.COMPANYBROKERFEEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYBROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERFEEID)
                .HasPrecision(38, 0);

            
                Property(e => e.APPLIESTOSDSORDER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.APPLIESTONONSDSORDER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FEEAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.CHARGEPARTICIPANTFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
