using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Rule_Grant_Type_Mapping_Configuration : EntityTypeConfiguration<BS__EMS_RULE_GRANT_TYPE_MAPPING>
    {
        public BS__EMS_Rule_Grant_Type_Mapping_Configuration()
        {
            Property(e => e.EMSAWARDTYPEID)
                .IsRequired();

            Property(e => e.RULEUID)
                .IsRequired();

            HasKey(e => new { e.EMSAWARDTYPEID, e.RULEUID });

            HasRequired(e => e.BS__EMS_Company_Rule)
                .WithMany()
                .HasForeignKey(e => e.RULEUID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_AWARD_TYPE)
                .WithMany()
                .HasForeignKey(e => e.EMSAWARDTYPEID)
                .WillCascadeOnDelete(true);
        }
    }
}
