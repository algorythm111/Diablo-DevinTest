using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ReportRestriction.Configurations
{
    /// <summary>
    /// Allows configuration to be performed on the <see cref="EMS_REPORT_RESTRICTION_REPORT_VALUE"/> type.    
    /// </summary>
    /// <inheritdoc cref="EntityTypeConfiguration{TEntityType}" />
    public class EMS_REPORT_RESTRICTION_REPORT_VALUE_Configuration : EntityTypeConfiguration<EMS_REPORT_RESTRICTION_REPORT_VALUE>
    {
        private const string Id = "ID";
        private const string LastModUserId = "LASTMODUSERID";

        public EMS_REPORT_RESTRICTION_REPORT_VALUE_Configuration()
        {
            ToTable(nameof(EMS_REPORT_RESTRICTION_REPORT_VALUE))
                .HasKey(e => e.ID);

            Property(e => e.ID)
                .HasColumnName(Id);

            Property(e => e.LASTMODUSERID)
                .HasColumnName(LastModUserId);

            //HasRequired(e => e.EMS_REPORT_RESTRICTION_SUBCATEGORY_VALUE)
            //    .WithMany(e => e.EMS_REPORT_RESTRICTION_REPORT_VALUE)
            //    .HasForeignKey(e => e.SUBCATEGORYVALUEID)
            //    .WillCascadeOnDelete();

            HasRequired(e => e.LOGI_EMS_REPORT)
                .WithMany()
                .HasForeignKey(e => e.REPORTID)
                .WillCascadeOnDelete(true);
        }
    }
}
