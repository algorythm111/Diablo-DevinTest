using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_ADVISOR_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_ADVISOR>
    {
        public EMS_PARTICIPANT_ADVISOR_Configuration()
        {
            
                Property(e => e.PARTICIPANTADVISORID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONTACTINFOID)
                .HasPrecision(38, 0);

            
                Property(e => e.ADVISORID)
                .HasPrecision(38, 0);

            
                Property(e => e.W8ONFILEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.W9ONFILEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACCOUNTACTIVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACCOUNTTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACCOUNTASSOCIATIONCODE)
                .IsUnicode(false);

            
                Property(e => e.SLOAONFILEFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ONLINETRADINGAGREEMENTONFILE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.WIREROUTINGNUMBER)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
