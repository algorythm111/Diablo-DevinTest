using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS_Configuration : EntityTypeConfiguration<EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS>
    {
        public EMS_PLAN_RETIREMENT_ELIGIBLE_SETTINGS_Configuration()
        {
            Property(e => e.ID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity)
                .IsRequired();

            Property(e => e.PLANID)
                .IsRequired();

            Property(e => e.ELIGIBLESHARESSETTING)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.PRORATIONTYPE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.CONSTANTRATIOOF)
                .IsOptional();

            Property(e => e.NUMERATORROUNDING)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.NUMERATORSTARTDATE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.NUMERATORSTARTDATETYPE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.NUMERATORENDDATE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.DENOMINATORROUNDING)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.DENOMINATORSTARTDATE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.DENOMINATORSTARTDATETYPE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.DENOMINATORENDDATE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.DENOMINATORENDDATETYPE)
                .IsOptional()
                .HasMaxLength(1);

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .IsRequired();

            Property(e => e.MONTHSCONSTANT)
                .IsOptional();

            Property(e => e.INCLUDEENDDATEINPRORATION)
                .IsRequired()
                .HasMaxLength(1);

            HasKey(e => e.ID);

            HasRequired(e => e.BS__EMS_STOCK_OPTION_PLAN)
                .WithMany()
                .HasForeignKey(e => e.PLANID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete(true);
            
        }
    }
}
