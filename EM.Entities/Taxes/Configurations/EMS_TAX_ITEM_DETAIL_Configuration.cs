using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_TAX_ITEM_DETAIL_Configuration : EntityTypeConfiguration<EMS_TAX_ITEM_DETAIL>
    {
        public EMS_TAX_ITEM_DETAIL_Configuration()
        {
            Property(e => e.TAXITEMID)
                .HasPrecision(38, 0);

            Property(e => e.RATEORAMOUNT)
                .HasPrecision(38, 0);

            Property(e => e.RATEORAMOUNTCODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.ANNUALSALARYLIMIT)
                .HasPrecision(38, 0);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);
            Property(e => e.TAXITEMDUEAMOUNT)
               .HasPrecision(38, 0);
            Property(e => e.TAXITEMRESIDUALAMOUNT)
               .HasPrecision(38, 0);
        }
    }
}
