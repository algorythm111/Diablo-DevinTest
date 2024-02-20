using System;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Companies.Configurations
{
    public class BS__EMS_Company_Rule_Configuration : EntityTypeConfiguration<BS__EMS_Company_Rule>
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

            Property(e => e.AGERANGEFROM)
                .HasMaxLength(10);

            Property(e => e.AGERANGETO)
                .HasMaxLength(10);

            Property(e => e.YEARSOFSERVICEFROM)
                .HasMaxLength(10);

            Property(e => e.YEARSOFSERVICETO)
                .HasMaxLength(10);

            Property(e => e.GRANTHOLDINGPERIODFROM)
                .HasMaxLength(10);

            Property(e => e.GRANTHOLDINGPERIODTO)
                .HasMaxLength(10);

            Property(e => e.APPLYTOTAXFICARE)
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
