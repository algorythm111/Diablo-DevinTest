using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Rule_Participant_Attribute_Mapping_Configuration : EntityTypeConfiguration<BS__EMS_RULE_EQUITYHOLDER_ATTRIBUTE_MAPPING>
    {
        public BS__EMS_Rule_Participant_Attribute_Mapping_Configuration()
        {
            Property(e => e.RULEUID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEID)
                .IsRequired();

            Property(e => e.EQUITYHOLDERATTRIBUTEVALUE)
                .IsRequired();

            HasRequired(e => e.BS__EMS_Company_Rule)
                .WithMany()
                .HasForeignKey(e => e.RULEUID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_EQUITYHOLDER_ATTRIBUTE)
                .WithMany()
                .HasForeignKey(e => e.EQUITYHOLDERATTRIBUTEID)
                .WillCascadeOnDelete(true); 
        }
    }
}
