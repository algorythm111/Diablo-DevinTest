using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Brokers.Configurations
{
    public class EMS_COMP_BROKER_REL_SETTING_Configuration : EntityTypeConfiguration<EMS_COMP_BROKER_REL_SETTING>
    {
        public EMS_COMP_BROKER_REL_SETTING_Configuration()
        {
            
                    Property(e => e.COMPANYBROKERRELSETTINGID)
                    .HasPrecision(38, 0);

            
                Property(e => e.COMPANYBROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERPARTICIPANTGROUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.DEFAULTBROKER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FIXTRANSACTIONBROKER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FAFACILITATESSDSEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FAFACILITATESNONSDSEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CSRFACILITATESSDSEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CSRFACILITATESNONSDSEXERCISE)
                .IsFixedLength()
                .IsUnicode(false);
            
        }
    }
}
