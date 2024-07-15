using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_EQUITYHOLDER_FILTERS_Configuration: EntityTypeConfiguration<EMS_EQUITYHOLDER_FILTERS>
    {
        public EMS_EQUITYHOLDER_FILTERS_Configuration()
        {
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.FILTERNAME)
                .IsRequired();

            Property(e => e.ISDELETED)
                .HasMaxLength(1)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
