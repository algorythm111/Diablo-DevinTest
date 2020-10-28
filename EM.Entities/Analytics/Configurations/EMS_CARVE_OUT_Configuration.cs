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

            Property(e => e.COMPANYID)
                .IsRequired();

            Property(e => e.CARVEOUTBASIS)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.CARVEOUTNAME)
                .HasMaxLength(255)
                .IsUnicode(false);

            Property(e => e.PAYOUTBASIS)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.RATEORAMOUNT)
                .IsOptional()
                .HasPrecision(38, 0);

            HasRequired(x => x.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(c => c.COMPANYID)
                .WillCascadeOnDelete();

            HasRequired(x => x.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(c => c.CREATEDBYUSERID);

            HasMany(e => e.EMS_CARVE_OUT_VALUE_DETAIL)
                .WithRequired(e => e.EMS_CARVE_OUT)
                .WillCascadeOnDelete();
        }
    }
}
