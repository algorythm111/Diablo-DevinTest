using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PourOver.Configuration
{
    public class EmsPlanPourOverConfiguration : EntityTypeConfiguration<EMS_PLAN_POUR_OVER>
    {
        private const string DefaultTableName = "EMS_PLAN_POUR_OVER";
        private const string Id = "PLANPOUROVERID";
        private const string EffectiveDate = "EFFECTIVEDATE";
        private const string PourOverTreatment = "POUROVERTREATMENT";
        private const string ActivityTypeId = "ACTIVITYTYPEID";
        private const string SourcePlanId = "SOURCEPLANID";
        private const string TargetPlanId = "TARGETPLANID";
        private const string SharesTransfered = "SHARESTRANSFERED";
        private const string CompanyId = "COMPANYID";
        private const string LastModDateTime = "LASTMODDATETIME";
        private const string LastModUserId = "LASTMODUSERID";
        private const string TriggerSource = "TRIGGERSOURCE";

        public EmsPlanPourOverConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id);

            // Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.EffectiveDate)
                .HasColumnName(EffectiveDate)
                .IsRequired();

            Property(v => v.PourOverTreatment)
                .HasColumnName(PourOverTreatment)
                .HasMaxLength(1)
                .IsRequired();

            Property(v => v.ActivityTypeId)
                .HasColumnName(ActivityTypeId)
                .IsRequired();

            Property(v => v.SourcePlanId)
                .HasColumnName(SourcePlanId)
                .IsRequired();

            Property(v => v.TargetPlanId)
                .HasColumnName(TargetPlanId)
                .IsRequired();

            Property(v => v.SharesTransfered)
                .HasColumnName(SharesTransfered)
                .HasPrecision(38, 4)
                .IsRequired();

            Property(v => v.CompanyId)
                .HasColumnName(CompanyId)
                .IsRequired();

            Property(v => v.LastModDateTime)
                .HasColumnName(LastModDateTime)
                .IsRequired();

            Property(v => v.LastModUserId)
                .HasColumnName(LastModUserId);

            Property(i => i.TriggerSource)
                .HasColumnName(TriggerSource);

            // Foreign key mappings
            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.CompanyId)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
               .WithMany()
               .HasForeignKey(e => e.LastModUserId)
               .WillCascadeOnDelete(false);

            HasRequired(e => e.BS__EMS_STOCK_OPTION_PLAN_SOURCE)
                .WithMany()
                .HasForeignKey(e => e.SourcePlanId)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.BS__EMS_STOCK_OPTION_PLAN_TARGET)
                .WithMany()
                .HasForeignKey(e => e.TargetPlanId)
                .WillCascadeOnDelete(false);

            HasRequired(e => e.EMS_PLAN_POUR_OVER_ACTIVITY_TYPE)
                .WithMany()
                .HasForeignKey(e => e.ActivityTypeId)
                .WillCascadeOnDelete(false);
        }
    }
}
