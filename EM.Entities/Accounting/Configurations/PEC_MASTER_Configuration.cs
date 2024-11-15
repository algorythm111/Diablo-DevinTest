using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Accounting.Configurations
{
    public class PEC_MASTER_Configuration : EntityTypeConfiguration<PEC_MASTER>
    {
        public PEC_MASTER_Configuration()
        {
            HasKey(lm => lm.PECMASTERID);

            HasRequired(lm => lm.LockdownMaster)
                .WithMany(u => u.PecMasters)
                .HasForeignKey(lm => lm.LOCKDOWNID)
                .WillCascadeOnDelete(false);

            // Configure self-referencing relationship for PRIORID
            HasOptional(p => p.Prior)
                .WithMany()
                .HasForeignKey(p => p.PRIORID)
                .WillCascadeOnDelete(false);

            // Configure self-referencing relationship for NEXTID
            HasOptional(p => p.Next)
                .WithMany()
                .HasForeignKey(p => p.NEXTID)
                .WillCascadeOnDelete(false);

            HasRequired(lm => lm.LastModUser)
                .WithMany(u => u.PEC_MASTERS)
                .HasForeignKey(lm => lm.LASTMODUSERID)
                .WillCascadeOnDelete(false);
        }
    }
}
