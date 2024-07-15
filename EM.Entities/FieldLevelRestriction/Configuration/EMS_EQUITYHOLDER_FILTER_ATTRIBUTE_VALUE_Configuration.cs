using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction.Configuration
{
    public class EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE_Configuration: EntityTypeConfiguration<EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE>
    {
        public EMS_EQUITYHOLDER_FILTER_ATTRIBUTE_VALUE_Configuration()
        {
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
        }
    }
}
