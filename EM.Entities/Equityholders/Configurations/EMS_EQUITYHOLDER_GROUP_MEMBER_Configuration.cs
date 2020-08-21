using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Equityholders.Configurations
{
    class EMS_EQUITYHOLDER_GROUP_MEMBER_Configuration : EntityTypeConfiguration<EMS_EQUITYHOLDER_GROUP_MEMBER>
    {
        public EMS_EQUITYHOLDER_GROUP_MEMBER_Configuration()
        {
            this.Property(e => e.ID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.EQUITYHOLDERGROUPID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.Property(e => e.EQUITYHOLDERID)
                .IsRequired()
                .HasPrecision(38, 0);

            this.HasRequired(e => e.EMS_EQUITYHOLDER_GROUP)
                .WithMany(g => g.GROUP_MEMBERS)
                .HasForeignKey(e => e.EQUITYHOLDERGROUPID)
                .WillCascadeOnDelete();

            this.HasRequired(e => e.EMS_EQUITYHOLDER)
                .WithMany(eqh => eqh.EMS_EQUITYHOLDER_GROUP_MEMBERSHIPS)
                .HasForeignKey(e => e.EQUITYHOLDERID)
                .WillCascadeOnDelete();
        }
    }
}
