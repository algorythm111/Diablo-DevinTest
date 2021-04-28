using System.Data.Entity.ModelConfiguration;

// ReSharper disable InconsistentNaming

namespace EM.Entities.InvestorView.Configurations
{
    internal sealed class INV_VIEW_COMPANY_LINK_Configuration : EntityTypeConfiguration<INV_VIEW_COMPANY_LINK>
    {
        public INV_VIEW_COMPANY_LINK_Configuration()
        {
            ToTable(nameof(INV_VIEW_COMPANY_LINK));

            HasKey(l => l.ID);

            Property(l => l.COMPANYID).IsRequired();
            Property(l => l.INVCOMPANYID).IsRequired();
            Property(l => l.INVFIRMID).IsRequired();
            Property(l => l.RECORDCREATEDBY).IsRequired();
            Property(l => l.RECORDCREATIONDATE);
            Property(l => l.RECORDLASTUPDATED).IsOptional();
            Property(l => l.RECORDLASTUPDATEDBY).IsOptional();
            Property(l => l.STATUS).HasMaxLength(10).IsRequired();
        }
    }
}