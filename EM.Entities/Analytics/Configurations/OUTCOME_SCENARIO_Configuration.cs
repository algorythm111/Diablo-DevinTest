using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Analytics.Configurations
{
    public class OUTCOME_SCENARIO_Configuration : EntityTypeConfiguration<EMS_OUTCOME_SCENARIO>
    {
        public OUTCOME_SCENARIO_Configuration()
        {

            Property(x => x.SCENARIONAME)
                .IsRequired()
                .HasMaxLength(55);

            Property(x => x.EXITDATE)
                .IsRequired();

            Property(x => x.ENTERPRISEVALUE)
                .HasPrecision(25,12)
                .IsRequired();

            Property(x => x.INVESTORBUYINVALUE)
                .HasPrecision(31, 6);

            HasRequired(x => x.COMPANY)
                .WithMany()
                .HasForeignKey(c => c.COMPANYID);

            HasRequired(x => x.CREATEDBYUSER)
                .WithMany()
                .HasForeignKey(c => c.CREATEDBYUSERID);

            HasRequired(x => x.LASTMODUSER)
               .WithMany()
               .HasForeignKey(c => c.LASTMODUSERID);

            HasMany(e => e.SCENARIO_ADJUSTMENTS)
                .WithRequired(e => e.OUTCOME_SCENARIO)
                .HasForeignKey(e => e.SCENARIOID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_OUTCOME_SCENARIO_LINKS)
                .WithRequired(e => e.EMS_OUTCOME_SCENARIO)
                .HasForeignKey(e => e.SCENARIOID)
                .WillCascadeOnDelete();
        }
    }
}
