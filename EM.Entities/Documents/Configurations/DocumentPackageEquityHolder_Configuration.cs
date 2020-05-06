using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DocumentPackageEquityHolder_Configuration : EntityTypeConfiguration<DocumentPackageEquityHolder>
    {
        public DocumentPackageEquityHolder_Configuration()
        {
            HasRequired(x => x.EMS_EQUITYHOLDER).WithMany();
            //Ignore(x => x.DOCUMENTPACKAGELINKTYPEID);
            Property(e => e.EQUITYHOLDERID).HasPrecision(38, 0).HasColumnName("ENTITYLINKID");
        }
    }
}
