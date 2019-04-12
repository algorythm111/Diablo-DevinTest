using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_DOCUMENT_LINK_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_DOCUMENT_LINK>
    {
        public EMS_PARTICIPANT_DOCUMENT_LINK_Configuration()
        {
            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.DOCID)
                .HasPrecision(38, 0);

            
                Property(e => e.PLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTPACKAGECODEID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEPACKAGECODEID)
                .HasPrecision(38, 0);

            
                Property(e => e.SOURCETYPE)
                .IsUnicode(false);

            
                Property(e => e.SOURCEID)
                .HasPrecision(38, 0);
        }
    }
}
