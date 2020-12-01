using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_PROPOSED_SECURITY_SCHEDULE_Configuration : EntityTypeConfiguration<EMS_PROPOSED_SECURITY_SCHEDULE>
    {
        public EMS_PROPOSED_SECURITY_SCHEDULE_Configuration()
        {
            Property(e => e.PROPOSEDSECURITYID)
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

            HasRequired(x => x.EMS_PROPOSED_SECURITIES)
                .WithMany()
                .HasForeignKey(c => c.PROPOSEDSECURITYID)
                .WillCascadeOnDelete();
        }
    }
}
