using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_DOCUMENT_FILE_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_DOCUMENT_FILE>
    {
        public EMS_PARTICIPANT_DOCUMENT_FILE_Configuration()
        {
            Property(e => e.DOCID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
