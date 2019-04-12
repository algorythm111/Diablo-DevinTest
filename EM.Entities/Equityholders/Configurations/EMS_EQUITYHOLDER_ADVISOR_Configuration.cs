using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_EQUITYHOLDER_ADVISOR_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_ADVISOR>
    {
        public EMS_EQUITYHOLDER_ADVISOR_Configuration()
        {
            Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.ACCOUNTNUMBER)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }

    }
}
