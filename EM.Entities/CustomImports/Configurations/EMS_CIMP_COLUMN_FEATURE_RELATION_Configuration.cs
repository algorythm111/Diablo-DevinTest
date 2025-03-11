using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_COLUMN_FEATURE_RELATION_Configuration : EntityTypeConfiguration<EMS_CIMP_COLUMN_FEATURE_RELATION>
    {
        public EMS_CIMP_COLUMN_FEATURE_RELATION_Configuration()
        {
            ToTable("EMS_CIMP_COLUMN_FEATURE_RELATION");

            HasKey(e => e.CIMPCOLUMNFEATURERELATIONID);

            Property(e => e.CIMPCOLUMNID)
                .IsRequired();

            Property(e => e.COMPANYFEATUREID)
                .IsRequired();
        }
    }
}
