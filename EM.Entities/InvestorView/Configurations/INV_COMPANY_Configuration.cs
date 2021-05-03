using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView.Configurations
{
    internal sealed class INV_COMPANY_Configuration : EntityTypeConfiguration<INV_COMPANY>
    {
        public INV_COMPANY_Configuration()
        {
            ToTable(nameof(INV_COMPANY));

            HasKey(c => c.ID);

            Property(c => c.ID).HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);
            Property(c => c.INVFIRMID).IsRequired();
            Property(c => c.NAME).HasMaxLength(60).IsRequired().IsUnicode(false);
        }
    }
}