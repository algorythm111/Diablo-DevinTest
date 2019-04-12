using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_FILE_TYPE_Configuration : EntityTypeConfiguration<EMS_COMPANY_FILE_TYPE>
    {
        public EMS_COMPANY_FILE_TYPE_Configuration()
        {
            Property(e => e.TYPEID)
                .HasPrecision(38, 0);

            Property(e => e.TYPE)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
