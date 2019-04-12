using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__COMPANY_LOOKUP_CATEGORY_Configuration : EntityTypeConfiguration<BS__COMPANY_LOOKUP_CATEGORY>
    {
        public BS__COMPANY_LOOKUP_CATEGORY_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.LOOKUPCATEGORYID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
        }
    }
}
