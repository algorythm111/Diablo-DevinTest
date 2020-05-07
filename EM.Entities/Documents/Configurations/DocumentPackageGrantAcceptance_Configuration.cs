using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageGrantAcceptance_Configuration : EntityTypeConfiguration<DocumentPackageGrantAcceptance>
    {
        public DocumentPackageGrantAcceptance_Configuration()
        {
            HasRequired(x => x.BS__LOOKUP_VALUE_GrantPackageCode).WithMany().HasForeignKey(x => x.GRANTPACKAGECODEID);
            Ignore(x => x.DESCRIPTION);
            Ignore(x => x.NAME);
            Property(x => x.GRANTPACKAGECODEID).HasPrecision(38, 0);
        }
    }
}
