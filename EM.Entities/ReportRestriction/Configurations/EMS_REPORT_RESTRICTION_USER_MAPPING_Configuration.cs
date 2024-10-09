using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_USER_MAPPING"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_REPORT_RESTRICTION_USER_MAPPING_Configuration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_USER_MAPPING>
    {
        private const string DefaultTableName = "EMS_REPORT_RESTRICTION_USER_MAPPING";
        private const string Id = "ID";
        private const string RestrictionId = "RESTRICTIONID";
        private const string UserId = "USERID";
        private const string UserRoleId = "USERROLEID";
        private const string LastModUserId = "LASTMODUSERID";
        private const string LastModDateTime = "LASTMODDATETIME";

        public EMS_REPORT_RESTRICTION_USER_MAPPING_Configuration(string tableName = DefaultTableName)
        {
            Property(e => e.ID)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.RESTRICTIONID)
                .HasColumnName(RestrictionId)
                .IsRequired();

            Property(e => e.USERID)
                .HasColumnName(UserId)
                .IsRequired();

            Property(e => e.USERROLEID)
                .HasColumnName(UserRoleId);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId)
                .IsRequired();

            Property(e => e.LASTMODDATETIME)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            //HasOptional(e => e.EMS_REPORT_RESTRICTION_ENTITY)
            //    .WithMany(e => e.EMS_REPORT_RESTRICTION_USER_MAPPING)
            //    .HasForeignKey(k => k.RESTRICTIONID)
            //    .WillCascadeOnDelete(true);
        }
    }
}
