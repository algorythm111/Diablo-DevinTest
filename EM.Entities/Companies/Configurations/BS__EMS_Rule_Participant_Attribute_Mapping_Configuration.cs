using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Rule_Participant_Attribute_Mapping_Configuration : EntityTypeConfiguration<BS__EMS_RULE_PARTICIPANT_ATTRIBUTE_MAPPING>
    {
        public BS__EMS_Rule_Participant_Attribute_Mapping_Configuration()
        {
            Property(e => e.RULEUID)
                .IsRequired();

            Property(e => e.PARTICIPANTATTRIBUTEID)
                .IsRequired();

            Property(e => e.PARTICIPANTATTRIBUTEVALUE)
                .IsRequired();

            HasRequired(e => e.BS__EMS_Company_Rule)
                .WithMany()
                .HasForeignKey(e => e.RULEUID)
                .WillCascadeOnDelete(true);

            HasRequired(e => e.EMS_Participant_Attribute)
                .WithMany()
                .HasForeignKey(e => e.PARTICIPANTATTRIBUTEID)
                .WillCascadeOnDelete(true); 
        }
    }
}
