using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Securities.Configurations
{
    public class EMS_SEEDCAPITAL_SECURITY_ISSUE_Configuration : EntityTypeConfiguration<EMS_SEEDCAPITAL_SECURITY_ISSUE>
    {
        public const string DefaultTableName = "EMS_SEEDCAPITAL_SEC_ISSUE";

        public EMS_SEEDCAPITAL_SECURITY_ISSUE_Configuration(string tableName = DefaultTableName)
        {
            ToTable(tableName);
            HasKey(e => e.ID);

            // property mappings
            Property(e => e.ID).HasColumnName("ID").HasDatabaseGeneratedOption(DatabaseGeneratedOption.None)
                .HasPrecision(38, 0).IsRequired();
            Property(e => e.COMPANYID).HasColumnName("COMPANYID").HasPrecision(38, 0).IsRequired();
            Property(e => e.CERTIFICATENUMBER).HasColumnName("CERTIFICATENUMBER").HasPrecision(38, 0).IsOptional();
            Property(e => e.ISSUEDATE).HasColumnName("ISSUEDATE").IsRequired();
            Property(e => e.ACTIVATEDDATE).HasColumnName("ACTIVATEDDATE").IsOptional();
            Property(e => e.DEBTISSUED).HasColumnName("DEBTISSUED").HasPrecision(38, 0).IsRequired();
            Property(e => e.STATUS).HasColumnName("STATUS").HasMaxLength(1).IsUnicode(false).IsRequired();
            Property(e => e.ISSUETYPECODE).HasColumnName("ISSUETYPECODE").HasMaxLength(1).IsUnicode(false).IsRequired();
            Property(e => e.EQUITYHOLDERID).HasColumnName("EQUITYHOLDERID").HasPrecision(38, 0).IsRequired();
            Property(e => e.REGISTEREDNAME).HasColumnName("REGISTEREDNAME").HasMaxLength(150).IsRequired().IsUnicode(false);
            Property(e => e.SEEDCAPITALID).HasColumnName("SEEDCAPITALID").HasPrecision(38, 0).IsRequired();
            Property(e => e.CONVERSIONDATE).HasColumnName("CONVERSIONDATE").IsOptional();
            Property(e => e.CONVERSIONREFERENCEID).HasColumnName("CONVERSIONREFERENCEID").HasPrecision(38, 0)
                .IsOptional();
            Property(e => e.DELETEDDATE).HasColumnName("DELETEDDATE").IsOptional();
            Property(e => e.REPAYMENTDATE).HasColumnName("REPAYMENTDATE").IsOptional();
            Property(e => e.ERRORINFO).HasColumnName("ERRORINFO").HasMaxLength(250).IsUnicode(false).IsOptional();
            Property(e => e.LASTMODDATETIME).HasColumnName("LASTMODDATETIME").IsOptional();
            Property(e => e.LASTMODROLEID).HasColumnName("LASTMODROLEID").IsOptional();
            Property(e => e.LASTMODUSERID).HasColumnName("LASTMODUSERID").IsOptional();
            Property(e => e.LASTMODCOMPANYFIRMID).HasColumnName("LASTMODCOMPANYFIRMID").IsOptional();
            Property(e => e.LASTMODEMPSALESREPID).HasColumnName("LASTMODEMPSALESREPID").IsOptional();
            Property(e => e.WARRANTCOVERAGE).HasColumnName("WARRANTCOVERAGE").HasMaxLength(1).IsOptional();
            Property(e => e.WARRANTCOVERAGEPERCENTAGE).HasColumnName("WARRANTCOVERAGEPERCENTAGE").HasPrecision(7, 4).IsOptional();

            // navigation properties
            HasRequired(e => e.BS__EMS_COMPANY).WithMany().HasForeignKey(e => e.COMPANYID);
            HasRequired(e => e.EMS_EQUITYHOLDER).WithMany().HasForeignKey(e => e.EQUITYHOLDERID);
            HasRequired(e => e.EmsSeedCapital).WithMany().HasForeignKey(e => e.SEEDCAPITALID);
            HasOptional(e => e.BS__EMS_SECURITY_ISSUE).WithMany().HasForeignKey(e => e.CONVERSIONREFERENCEID);
            HasRequired(e => e.BS__EMS_SECURITIES).WithMany().HasForeignKey(e => e.CONVERSIONSECURITYID);
        }
    }
}