using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Equityholders.Configurations
{
    class EMS_EQUITYHOLDER_GROUP_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_GROUP>
    {
        public EMS_EQUITYHOLDER_GROUP_Configuration()
        {
            this.Property(e => e.ID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.HEADEQUITYHOLDERID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.CREATIONDATETIME)
                .IsRequired();

            this.Property(e => e.CREATEDBYUSERID)
                .HasPrecision(38, 0);

            this.Property(e => e.LASTMODDATETIME)
                .IsRequired();

            this.Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            this.HasRequired(e => e.HEADEQUITYHOLDER)
                .WithOptional(e => e.EMS_EQUITYHOLDER_GROUP)
                .WillCascadeOnDelete();
        }
    }
}
