using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Management.Configurations
{
    public class EASIMGT_PRODUCT_ITEM_Configuration : EntityTypeConfiguration<EASIMGT_PRODUCT_ITEM>
    {
        public EASIMGT_PRODUCT_ITEM_Configuration()
        {
            Property(e => e.PRODUCTITEMID)
                .HasPrecision(38, 0);

            Property(e => e.PRODUCTCODE)
                .IsUnicode(false);

            Property(e => e.PRODUCTTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            HasMany(e => e.EASIMGT_COMPANY_PRODUCT)
                .WithOptional(e => e.EASIMGT_PRODUCT_ITEM)
                .WillCascadeOnDelete();
        }
    }
}
