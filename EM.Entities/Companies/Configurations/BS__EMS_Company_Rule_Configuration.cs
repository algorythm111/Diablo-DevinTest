using System;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Company_Rule_Configuration : EntityTypeConfiguration<BS__EMS_COMPANY_RULE>
    {
        public BS__EMS_Company_Rule_Configuration()
        {
            Property(e => e.RULEUID) // Configure RULEUID to generate new GUID
                 .IsRequired()
                 .HasColumnType("RAW(16)")
                 .HasColumnAnnotation("Default", Guid.NewGuid());

            Property(e => e.COMPANYID)
                .IsRequired();

            Property(e => e.RULEID)
                .IsRequired()
                .HasMaxLength(10);

            Property(e => e.AGERANGETYPE)
                .HasMaxLength(1);

            Property(e => e.AGERANGEFROM);

            Property(e => e.AGERANGETO);
            Property(e => e.AGERANGEDERIVATION);

            Property(e => e.AGERANGETYPEDERIVATION)
                .HasMaxLength(1);

            Property(e => e.YEARSOFSERVICETYPE)
                .HasMaxLength(1);

            Property(e => e.YEARSOFSERVICEFROM);

            Property(e => e.YEARSOFSERVICETO);
            Property(e => e.YEARSOFSERVICEDERIVATION);

            Property(e => e.YEARSOFSERVICETYPEDERIVATION)
                .HasMaxLength(1);

            Property(e => e.GRANTHOLDINGPERIODTYPE)
                .HasMaxLength(1);

            Property(e => e.GRANTHOLDINGPERIODFROM);

            Property(e => e.GRANTHOLDINGPERIODTO);
            Property(e => e.GRANTHOLDINGPERIODDERIVATION);

            Property(e => e.GRANTHOLDINGPERIODTYPEDERIVATION)
                .HasMaxLength(1);

            Property(e => e.GRANTDATE);
            Property(e => e.GRANTDATESELECTIONTYPE)
                .HasMaxLength(1);

            Property(e => e.APPLYTOTAXATIONRE)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.APPLYTOFRRE)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.ISDELETED)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.CREATIONDATE)
                .IsRequired();

            Property(e => e.CREATEDBYUSERID)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .IsRequired();

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            HasKey(e => e.RULEUID);

            HasIndex(e => e.RULEID)
                .IsUnique();

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete(true);
        }
    }
}
