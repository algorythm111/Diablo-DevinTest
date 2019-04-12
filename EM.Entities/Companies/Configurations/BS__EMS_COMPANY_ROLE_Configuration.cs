using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_COMPANY_ROLE_Configuration : EntityTypeConfiguration<BS__EMS_COMPANY_ROLE>
    {
        public BS__EMS_COMPANY_ROLE_Configuration()
        {
            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.ROLENAME)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EMS_REPORT_ROLE_VISIBILITY)
                .WithRequired(e => e.BS__EMS_COMPANY_ROLE)
                .HasForeignKey(e => new { e.COMPANYID, e.ROLEID });

            HasMany(e => e.BS__EMS_COMPANY_ROLE_USER)
                .WithRequired(e => e.BS__EMS_COMPANY_ROLE)
                .HasForeignKey(e => new { e.ROLEID, e.COMPANYID });
        }
    }
}
