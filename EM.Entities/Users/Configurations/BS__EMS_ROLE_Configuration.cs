using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class BS__EMS_ROLE_Configuration : EntityTypeConfiguration<BS__EMS_ROLE>
    {
        public BS__EMS_ROLE_Configuration()
        {
            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.ROLENAME)
                .IsUnicode(false);

            Property(e => e.STANDARDROLE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.COMPANYREQUIRED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PARENTROLEID)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.PROXYEQUITYHOLDERIDREQUIRED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.PROXYCOMPANYREQUIRED)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsRequired()
                .IsUnicode(false);

            Property(e => e.UDBIDATAENABLED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ACTIVE)
                .IsFixedLength()
                .IsUnicode(false);

            HasMany(e => e.BS__EMS_WEB_SITE_SESSION)
                .WithOptional(e => e.BS__EMS_ROLE)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_REPORT_COMPANY)
                .WithRequired(e => e.BS__EMS_ROLE)
                .WillCascadeOnDelete(true);

            //HasMany(e => e.EMS_WORKFLOW_EMAIL)
            //    .WithOptional(e => e.BS__EMS_ROLE)
            //    .WillCascadeOnDelete();

            //HasMany(e => e.EMS_HOMEPAGE_MESSAGE)
            //    .WithRequired(e => e.BS__EMS_ROLE)
            //    .WillCascadeOnDelete(false);

            HasOptional(e => e.ESPP_NOTIFICATION_PREFERENCE)
                .WithRequired(e => e.BS__EMS_ROLE)
                .WillCascadeOnDelete();

            HasMany(e => e.LOGI_EMS_ROLE_GROUP_MAPPING)
            .WithRequired(r => r.BS__EMS_ROLE)
            .HasForeignKey(k => k.RoleId);
        }
    }
}
