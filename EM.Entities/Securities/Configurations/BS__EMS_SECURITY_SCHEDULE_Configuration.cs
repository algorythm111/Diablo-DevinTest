using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class BS__EMS_SECURITY_SCHEDULE_Configuration : EntityTypeConfiguration<BS__EMS_SECURITY_SCHEDULE>
    {
        public BS__EMS_SECURITY_SCHEDULE_Configuration()
        {
            Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            Property(e => e.SCHEDULETYPE)
                .IsFixedLength()
                .HasMaxLength(1)
                .IsUnicode(false);

            Property(e => e.STARTDATE)
                .IsRequired();

            Property(e => e.EXPIRATIONDATE)
                .IsOptional();

            Property(e => e.VALUE)
                .HasPrecision(38, 0);

            HasRequired(x => x.BS__EMS_SECURITIES)
                .WithMany()
                .HasForeignKey(c => c.SECURITYID)
                .WillCascadeOnDelete();
        }
    }
}
