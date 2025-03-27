using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_LAYOUT_Configuration : EntityTypeConfiguration<EMS_CIMP_LAYOUT>
    {
        public EMS_CIMP_LAYOUT_Configuration()
        {
            ToTable("EMS_CIMP_LAYOUT");

            HasKey(e => new { e.CIMPLAYOUTID, e.CIMPFILETYPEID });

            Property(e => e.CIMPLAYOUTID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(e => e.CIMPFILETYPEID)
                .IsRequired();

            Property(e => e.CONNECTORCOMPANYFILEID)
                .IsRequired();

            Property(e => e.COMPANYID)
                .IsRequired();

            Property(e => e.NAME)
                .IsRequired()
                .HasMaxLength(200);

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            Property(e => e.ACTIONTYPE)
                .IsRequired()
                .HasMaxLength(1);
            Property(e => e.ISACTIVE)
                .IsRequired()
                .HasMaxLength(1);
            Property(e => e.OPERATIONTYPE)
                .IsRequired();

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


            HasRequired(e => e.EMS_CIMP_FILE_TYPE)
                .WithMany()
                .HasForeignKey(e => e.CIMPFILETYPEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_CONNECTOR_COMPANY_FILE)
                .WithMany()
                .HasForeignKey(e => e.CONNECTORCOMPANYFILEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.BS__EMS_COMPANY)
                .WithMany()
                .HasForeignKey(e => e.COMPANYID)
                .WillCascadeOnDelete();

            HasMany(e => e.EMS_CIMP_LAYOUT_COLUMNS)
                .WithRequired(e => e.EMS_CIMP_LAYOUT)
                .HasForeignKey(e => new { e.CIMPLAYOUTID, e.CIMPFILETYPEID })
                .WillCascadeOnDelete();

            HasOptional(e => e.BS__EMS_USER)
                .WithMany()
                .HasForeignKey(e => e.LASTMODUSERID)
                .WillCascadeOnDelete();

            HasIndex(e => new { e.CIMPLAYOUTID, e.CIMPFILETYPEID })
                .IsUnique()
                .HasName("ems_cimp_layout_uk1");
        }
    }
}
