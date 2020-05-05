using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Documents.Configurations
{
    public class DOCUMENT_PACKAGE_RECIPIENT_Configuration : EntityTypeConfiguration<DOCUMENT_PACKAGE_RECIPIENT>
    {
        public DOCUMENT_PACKAGE_RECIPIENT_Configuration()
        {
            ToTable("DOCUMENT_PACKAGE_RECIPIENT");
            HasKey(x => x.DOCUMENTPACKAGERECIPIENTID);
            HasRequired(x => x.DOCUMENT_PACKAGE).WithMany(x => x.DOCUMENT_PACKAGE_RECIPIENTS);
            HasOptional(x => x.EMS_EQUITYHOLDER).WithMany();
            HasOptional(x => x.BS__EMS_CONTACT_INFO).WithMany();
            HasOptional(x => x.BS__LOOKUP_VALUE_DistributionGroup).WithMany().HasForeignKey(x => x.DISTRIBUTIONGROUPID);
            Property(e => e.CONTACTINFOID).HasPrecision(38, 0);
            Property(e => e.DISTRIBUTIONGROUPID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTPACKAGEID).HasPrecision(38, 0);
            Property(e => e.DOCUMENTPACKAGERECIPIENTID).HasPrecision(38, 0);
            Property(e => e.EQUITYHOLDERID).HasPrecision(38, 0);
            Property(e => e.LASTMODUSERID).HasPrecision(38, 0);
            Property(e => e.ORDINAL).HasPrecision(38, 0);
        }
    }
}
