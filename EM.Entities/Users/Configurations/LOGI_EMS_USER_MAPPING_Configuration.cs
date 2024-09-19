using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Users.Configurations
{
    public class LOGI_EMS_USER_MAPPING_Configuration : EntityTypeConfiguration<LOGI_EMS_USER_MAPPING>
    {
        private const string DefaultTableName = "LOGI_EMS_USER_MAPPING";
        private const string Id = "ID";
        private const string UserId = "USERID";
        private const string DundasUserId = "DUNDASUSERID";
        private const string LogiUserName = "LOGIUSERNAME";
        private const string ComposerUserId = "COMPOSERUSERID";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string UniqueUserConstraintName = "LOGI_EMS_USER_MAPPING_USER_UK";
        private const string UniqueLogiAccountConstraintName = "LOGI_EMS_USER_MAPPING_ACCOUNT_ID_ACCOUNT_NAME_UK";
        public LOGI_EMS_USER_MAPPING_Configuration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id)
                .HasIndex(u => new { u.UserId }).IsUnique()
                .HasName(UniqueUserConstraintName);
            ToTable(tableName)
                .HasIndex(u => new { u.DundasUserId, u.LogiUserName }).IsUnique()
                .HasName(UniqueLogiAccountConstraintName);
            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
            Property(e => e.UserId)
                .HasColumnName(UserId)
                .HasPrecision(38, 0)
                .IsRequired();
            Property(v => v.LogiUserName)
                .HasColumnName(LogiUserName)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();
            Property(v => v.ComposerUserId)
                .HasColumnName(ComposerUserId)
                .HasMaxLength(32);
            Property(v => v.DundasUserId)
             .HasColumnName(DundasUserId)
             .IsRequired();
            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();
            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId)
                .HasPrecision(38, 0);
            HasRequired(e => e.BS__EMS_USER_USERID)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .WillCascadeOnDelete(true);
            HasRequired(e => e.BS__EMS_USER_LASTMODUSERID)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);
        }

    }
}
