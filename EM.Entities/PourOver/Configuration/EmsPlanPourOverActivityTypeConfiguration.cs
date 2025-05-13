using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.PourOver.Configuration
{
    public class EmsPlanPourOverActivityTypeConfiguration : EntityTypeConfiguration<EMS_PLAN_POUR_OVER_ACTIVITY_TYPE>
    {
        private const string DefaultTableName = "EMS_PLAN_POUR_OVER_ACTIVITY_TYPE";
        private const string Id = "ACTIVITYTYPEID";
        private const string ActivityTypeName = "ACTIVITYTYPENAME";

        public EmsPlanPourOverActivityTypeConfiguration(string tableName = DefaultTableName)
        {
            // Table and key mappings
            ToTable(tableName)
                .HasKey(k => k.Id);

            //Property Mappings
            Property(e => e.Id)
                .HasColumnName(Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(v => v.ActivityTypeName)
                .HasColumnName(ActivityTypeName)
                .HasMaxLength(200)
                .IsFixedLength()
                .IsUnicode(false)
                .IsRequired();
        }
    }
}
