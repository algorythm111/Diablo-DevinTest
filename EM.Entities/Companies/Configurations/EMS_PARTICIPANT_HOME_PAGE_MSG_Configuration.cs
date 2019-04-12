using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_PARTICIPANT_HOME_PAGE_MSG_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_HOME_PAGE_MSG>
    {
        public EMS_PARTICIPANT_HOME_PAGE_MSG_Configuration()
        {
            Property(e => e.PARTICIPANTHOMEPAGEMSGID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.PUBLICORPRIVATE)
                .IsUnicode(false);

            Property(e => e.MESSAGE)
                .IsUnicode(false);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
