using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_AWARD_LOAN_Configuration : EntityTypeConfiguration<EMS_AWARD_LOAN>
    {
        public EMS_AWARD_LOAN_Configuration()
        {
            
                Property(e => e.AWARDLOANID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.LOANNUMBER)
                .IsUnicode(false);

            
                Property(e => e.LOANGROUP)
                .IsUnicode(false);

            
                Property(e => e.LOANSTATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.EMS_LOAN_PAYMENT)
                .WithOptional(e => e.EMS_AWARD_LOAN)
                .WillCascadeOnDelete();
        }
    }
}
