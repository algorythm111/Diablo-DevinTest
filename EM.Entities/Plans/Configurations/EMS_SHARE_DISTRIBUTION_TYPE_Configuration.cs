using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Plans.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_SHARE_DISTRIBUTION_TYPE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_SHARE_DISTRIBUTION_TYPE_Configuration : EntityTypeConfiguration<EMS_SHARE_DISTRIBUTION_TYPE>
    {
        private const string DEFAULT_TABLE_NAME = "EMS_SHARE_DISTRIBUTION_TYPE";
        private const string SHARE_DISTRIBUTION_TYPE_ID = "SHAREDISTRIBUTIONTYPEID";
        private const string SHARE_DISTRIBUTION_TYPE = "SHAREDISTRIBUTIONTYPE";
        private const string DESCRIPTION = "DESCRIPTION";
        private const string LAST_MOD_DATE_TIME = "LASTMODDATETIME";
        private const string LAST_MOD_USER_ID = "LASTMODUSERID";

        private const string UNIQUE_CONSTRAINT_NAME = "EMS_SHARE_DISTRIBUTION_TYPE_DISTRIBUTIONTYPE_UK";

        public EMS_SHARE_DISTRIBUTION_TYPE_Configuration(string tableName = DEFAULT_TABLE_NAME)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.ShareDistributionTypeId)
                .HasIndex(u => new { u.ShareDistributionType }).IsUnique().HasName(UNIQUE_CONSTRAINT_NAME);

            //Property Mappings
            Property(e => e.ShareDistributionTypeId)
                .HasColumnName(SHARE_DISTRIBUTION_TYPE_ID)
                .IsRequired();


            Property(v => v.ShareDistributionType)
                .HasColumnName(SHARE_DISTRIBUTION_TYPE)
                .HasMaxLength(50)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();

            Property(v => v.Description)
                .HasColumnName(DESCRIPTION)
                .HasMaxLength(100)
                .IsFixedLength()
                .IsUnicode(false);

            Property(v => v.LastModDateTime)
               .HasColumnName(LAST_MOD_DATE_TIME)
               .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LAST_MOD_USER_ID)
                .HasPrecision(38, 0);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LastModUserId)
                .WillCascadeOnDelete(false);

            HasMany(e => e.EMS_RS_SHARE_DISTRIBUTIONS)
             .WithRequired(e => e.EMS_SHARE_DISTRIBUTION_TYPE)
             .HasForeignKey(e => e.ShareDistributionTypeId)
             .WillCascadeOnDelete(false);
        }
    }
}
