using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class EMS_GRANT_MOBILITY_TAXATION_Configuration : EntityTypeConfiguration<EMS_GRANT_MOBILITY_TAXATION>
    {
        public EMS_GRANT_MOBILITY_TAXATION_Configuration()
        {
            // Table & PK configuration
            ToTable(nameof(EMS_GRANT_MOBILITY_TAXATION))
                .HasKey(e => e.Id)
                .Property(e => e.Id)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            
            // Property configurations
            Property(e => e.CalculatedMobility)
                .HasPrecision(5, 2)
                .IsRequired();
            Property(e => e.CompanyId).IsRequired();
            Property(e => e.FromDate).IsRequired();
            Property(e => e.GrantId).IsRequired();
            Property(e => e.ManualMobility)
                .HasPrecision(5, 2)
                .IsOptional();
            Property(e => e.TaxGroupLookupId).IsRequired();
            Property(e => e.ToDate).IsRequired();
            
            // Navigation properties
            HasRequired(e => e.Grant)
                .WithMany(g => g.EMS_GRANT_MOBILITY_TAXATION)
                .HasForeignKey(e => e.GrantId);
            HasRequired(e => e.TaxGroupLookup)
                .WithMany()
                .HasForeignKey(e => e.TaxGroupLookupId);
        }
    }
}