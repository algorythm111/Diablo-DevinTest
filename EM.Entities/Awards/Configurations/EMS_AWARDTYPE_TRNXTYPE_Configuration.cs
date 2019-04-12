using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARDTYPE_TRNXTYPE_Configuration : EntityTypeConfiguration<EMS_AWARDTYPE_TRNXTYPE>
    {
        public EMS_AWARDTYPE_TRNXTYPE_Configuration()
        {
            Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            Property(e => e.AWARDTYPECODE)
                .IsUnicode(false);
        }
    }
}
