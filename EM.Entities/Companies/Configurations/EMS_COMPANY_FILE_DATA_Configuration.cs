using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_FILE_DATA_Configuration : EntityTypeConfiguration<EMS_COMPANY_FILE_DATA>
    {
        public EMS_COMPANY_FILE_DATA_Configuration()
        {
            Property(e => e.FILEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);
        }
    }
}
