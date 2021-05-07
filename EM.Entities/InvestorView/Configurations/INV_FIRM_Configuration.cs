using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView.Configurations
{
    internal sealed class INV_FIRM_Configuration : EntityTypeConfiguration<INV_FIRM>
    {
        public INV_FIRM_Configuration()
        {
            ToTable(nameof(INV_FIRM));

            HasKey(f => f.ID);

            Property(f => f.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(f => f.NAME).HasMaxLength(255).IsRequired().IsUnicode(false);

            HasMany(f => f.INV_COMPANIES)
                .WithRequired(c => c.INV_FIRM)
                .HasForeignKey(c => c.INVFIRMID);
        }
    }
}