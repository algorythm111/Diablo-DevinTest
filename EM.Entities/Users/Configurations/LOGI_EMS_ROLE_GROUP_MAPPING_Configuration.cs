using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class LOGI_EMS_ROLE_GROUP_MAPPING_Configuration : EntityTypeConfiguration<LOGI_EMS_ROLE_GROUP_MAPPING>
    {
        private const string DefaultTableName = "LOGI_EMS_ROLE_GROUP_MAPPING";
        private const string Id = "ID";
        private const string RoleId = "ROLEID";
        private const string LogiGroupId = "LOGIGROUPID";
        private const string GroupName = "GROUPNAME";
        private const string SecurityLevel = "SECURITYLEVEL";
        private const string ComposerPrivilegesAdded = "COMPOSERPRIVILEGESADDED";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueRoleGroupConstraintName = "LOGI_EMS_ROLE_GROUP_MAPPING_ROLE_LOGI_GROUP_UK";
        public LOGI_EMS_ROLE_GROUP_MAPPING_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.RoleId, u.LogiGroupId }).IsUnique()
                .HasName(UniqueRoleGroupConstraintName);
            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
            Property(e => e.RoleId)
                .HasColumnName(RoleId)
               .HasPrecision(38, 0)
               .IsRequired();
            Property(v => v.LogiGroupId)
             .HasColumnName(LogiGroupId)
             .IsRequired();
            Property(v => v.GroupName)
            .HasColumnName(GroupName)
            .IsRequired();
            Property(e => e.SecurityLevel)
                .HasColumnName(SecurityLevel)
               .IsRequired();
            Property(e => e.ComposerPrivilegesAdded)
               .HasColumnName(ComposerPrivilegesAdded)
               .HasMaxLength(1)
               .IsFixedLength()
               .IsUnicode(false);
            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();
            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);
            HasRequired(e => e.BS__EMS_ROLE)
              .WithMany()
              .HasForeignKey(e => e.RoleId)
              .WillCascadeOnDelete(true);
            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }

    }
}
