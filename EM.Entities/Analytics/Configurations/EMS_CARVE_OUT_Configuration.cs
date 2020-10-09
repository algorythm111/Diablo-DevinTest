using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Analytics.Configurations
{
    public class EMS_CARVE_OUT_Configuration : EntityTypeConfiguration<EMS_CARVE_OUT>
    {
        public EMS_CARVE_OUT_Configuration()
        {
            Property(e => e.CARVEOUTID)
                .IsRequired();

            Property(e => e.CREATEDATETIME)
                .IsRequired();

            Property(e => e.ISSUEDATE)
                .IsRequired();

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            Property(e => e.CREATEDBYUSERID)
                .IsRequired();

            Property(e => e.CARVEOUTID)
                .IsRequired();

            Property(e => e.COMPANYID)
                .IsRequired();

            Property(e => e.CARVEOUTBASIS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CARVEOUTNAME)
                .IsUnicode(false);

            Property(e => e.PAYOUTBASIS)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RATEORAMOUNT)
                .HasPrecision(38, 0);
        }
    }
}
