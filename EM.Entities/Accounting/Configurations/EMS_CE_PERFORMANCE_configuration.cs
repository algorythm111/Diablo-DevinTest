using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class EMS_CE_PERFORMANCE_configuration : EntityTypeConfiguration<EMS_CE_PERFORMANCE>
    {
        public EMS_CE_PERFORMANCE_configuration()
        {

            Property(e => e.PERFORMANCEFACTORID)
             .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);

            Property(e => e.AWARDTYPE)
                .IsUnicode(false);

            Property(e => e.AWARDID)
                .HasPrecision(38, 0);

            Property(e => e.PERFORMANCEFACTOR)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.AWARDNUMBER)
                .IsUnicode(false);

            Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            Property(e => e.NOOFSHARES)
                .HasPrecision(38, 0);

            Property(e => e.SOURCE_FLAG)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.GRANTPACKAGECODEID)
                .HasPrecision(38, 0);

            Property(e => e.METRIC)
                .HasPrecision(38, 0);
        }

    }
}
