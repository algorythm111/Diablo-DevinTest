using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.FieldLevelRestriction
{
    public class EMS_EQUITYHOLDER_FILTER_USER_MAPPING_Configuration: EntityTypeConfiguration<EMS_EQUITYHOLDER_FILTER_USER_MAPPING>
    {
        public EMS_EQUITYHOLDER_FILTER_USER_MAPPING_Configuration()
        {
            Property(e => e.ID)
                .HasColumnName("ID")
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();
        }
    }
}
