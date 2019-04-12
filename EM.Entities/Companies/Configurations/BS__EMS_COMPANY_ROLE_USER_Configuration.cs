using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_COMPANY_ROLE_USER_Configuration : EntityTypeConfiguration<BS__EMS_COMPANY_ROLE_USER>
    {
        public BS__EMS_COMPANY_ROLE_USER_Configuration()
        {
            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            Property(e => e.SECURITYLEVEL)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.SSOFEDERATIONID)
                .IsUnicode(false);

            Property(e => e.NSTICKET)
                .IsUnicode(false);

            HasRequired(e => e.BS__EMS_USER_ROLE)
                .WithMany(e => e.BS__EMS_COMPANY_ROLE_USER)
                .HasForeignKey(e => new {e.ROLEID,e.USERID});
            
            HasMany(e => e.EMS_EQUITYHOLDER_ADVISOR)
                .WithRequired(e => e.BS__EMS_COMPANY_ROLE_USER)
                .HasForeignKey(e => new { e.ROLEID, e.COMPANYID, e.USERID });
        }
    }
}
