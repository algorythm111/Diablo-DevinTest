using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_COMPANY_CONTACT_Configuration : EntityTypeConfiguration<EMS_COMPANY_CONTACT>
    {
        public EMS_COMPANY_CONTACT_Configuration()
        {
            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.CONTACTTYPEID)
                .HasPrecision(38, 0);

            Property(e => e.CONTACTINFOID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            //HasMany(e => e.EQUITYHODLER_COMPANY_CONTACTS)
            //    .WithRequired(m => m.EMS_COMPANY_CONTACT)
            //    .HasForeignKey(m => m.COMPANYCONTACTID)
            //    .WillCascadeOnDelete();
        }
    }
}
