using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_EXERCISE_TRANSACTION_Configuration: EntityTypeConfiguration<EMS_EXERCISE_TRANSACTION>
    {
        public EMS_EXERCISE_TRANSACTION_Configuration()
        {
            ToTable("EMS_EXERCISE_TRANSACTION");

            HasKey(e => new { e.ID, e.EXERCISEID });

            Property(e => e.ID)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.EXERCISEID)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.PARENTID)
                .HasPrecision(38, 0);

            Property(e => e.FUNDING)
                .HasMaxLength(10);
        }
    }
}
