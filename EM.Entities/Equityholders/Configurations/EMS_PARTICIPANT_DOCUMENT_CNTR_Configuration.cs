using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_DOCUMENT_CNTR_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_DOCUMENT_CNTR>
    {
        public EMS_PARTICIPANT_DOCUMENT_CNTR_Configuration()
        {

            Property(e => e.COMPANYID)
            .HasPrecision(38, 0);
            
            Property(e => e.LASTMODUSERID)
             .HasPrecision(38, 0);
        }
    }
}
