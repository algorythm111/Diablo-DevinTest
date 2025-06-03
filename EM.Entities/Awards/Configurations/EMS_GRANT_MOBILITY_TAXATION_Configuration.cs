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
                .HasKey(e => e.ID)
                .Property(e => e.ID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            // Property configurations
            Property(e => e.CALCULATEDMOBILITY).HasPrecision(5, 2).IsRequired();
            Property(e => e.FROMDATE).IsRequired();
            Property(e => e.GRANTID).IsOptional();
            Property(e => e.MANUALMOBILITY).HasPrecision(5, 2).IsOptional();
            Property(e => e.RSAWARDID).IsOptional();
            Property(e => e.TAXGROUPLOOKUPID).IsRequired();
            Property(e => e.TODATE).IsRequired();
            Property(e => e.SEGMENTNUMBER).IsRequired();
            Property(e => e.VESTDATES).IsRequired();

            Property(e => e.NUMERATOR).IsRequired();
            Property(e => e.DENOMINATOR).IsRequired();
            Property(e => e.MOBILITYSETTINGTYPE).IsRequired();
             
        // Navigation properties
        HasOptional(e => e.Grant)
                .WithMany(g => g.EMS_GRANT_MOBILITY_TAXATION)
                .HasForeignKey(e => e.GRANTID);
            HasOptional(e => e.RsAward)
                .WithMany(a => a.EMS_GRANT_MOBILITY_TAXATION)
                .HasForeignKey(e => e.RSAWARDID);
            HasRequired(e => e.TaxGroupLookup)
                .WithMany()
                .HasForeignKey(e => e.TAXGROUPLOOKUPID);
        }
    }
}