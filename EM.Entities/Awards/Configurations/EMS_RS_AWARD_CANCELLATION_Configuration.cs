using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_RS_AWARD_CANCELLATION_Configuration : EntityTypeConfiguration<EMS_RS_AWARD_CANCELLATION>
    {
        public EMS_RS_AWARD_CANCELLATION_Configuration()
        {
            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESCANCELLED)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTSEQUENCENO)
                .IsUnicode(false);

            
                Property(e => e.RSCANCELLATIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLATIONREASON)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DESHARESCANCELLED)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCTRANSACTIONNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLATIONCOMMENT)
                .IsUnicode(false);

                Property(e => e.DEUISSUEDPOSTPERFEVENT)
                    .IsFixedLength()
                    .IsUnicode(false);


            HasMany(e => e.EMS_DEU_CANCELLATION)
                .WithOptional(e => e.EMS_RS_AWARD_CANCELLATION)
                .WillCascadeOnDelete();
        }
    }
}
