using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_COMPANY_TYPE_Configuration : EntityTypeConfiguration<EASIMGT_COMPANY_TYPE>
    {
        public EASIMGT_COMPANY_TYPE_Configuration()
        {
            Property(e => e.COMPANYTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYTYPE)
                .IsUnicode(false);

            HasMany(e => e.BS__EMS_COMPANY)
                .WithRequired(e => e.EASIMGT_COMPANY_TYPE)
                .WillCascadeOnDelete(false);
        }
    }
}
