using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_TX_PMNT_METHOD_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_TX_PMNT_METHOD>
    {
        public EMS_RS_AWARD_TX_PMNT_METHOD_Configuration()
        {
            Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            Property(e => e.TAXPAYMENTMETHOD)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SHAREELECTION)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
