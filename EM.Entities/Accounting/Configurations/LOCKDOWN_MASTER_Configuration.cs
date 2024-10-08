using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class LOCKDOWN_MASTER_Configuration : EntityTypeConfiguration<LOCKDOWN_MASTER>
    {
        public LOCKDOWN_MASTER_Configuration()
        {
            HasKey(lm => lm.LOCKDOWNID);

            HasRequired(lm => lm.CREATEDBYUSER)
                .WithMany(u => u.LOCKDOWN_MASTERS)
                .HasForeignKey(lm => lm.CREATEDBYUSERID)
                .WillCascadeOnDelete(false);
        }
    }
}
