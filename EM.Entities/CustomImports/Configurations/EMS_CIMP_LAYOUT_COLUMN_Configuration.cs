using EM.Utilities.Extensions;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.CustomImports.Configurations
{
    public class EMS_CIMP_LAYOUT_COLUMN_Configuration : EntityTypeConfiguration<EMS_CIMP_LAYOUT_COLUMN>
    {
        public EMS_CIMP_LAYOUT_COLUMN_Configuration()
        {
            ToTable("EMS_CIMP_LAYOUT_COLUMN");

            HasKey(e => e.CIMPLAYOUTCOLUMNID);
            Property(e => e.CIMPLAYOUTCOLUMNID)
                .HasDatabaseGeneratedOption(DatabaseGeneratedOption.Identity);

            Property(e => e.CIMPFILETYPEID)
                .IsRequired();

            Property(e => e.CIMPLAYOUTID)
                .IsRequired();

            Property(e => e.CIMPCOLUMNID)
                .IsRequired();

            Property(e => e.COLUMNORDER)
                .IsRequired()
                .HasPrecision(38, 0);

            Property(e => e.TITLE)
                .HasMaxLength(1000);

            Property(e => e.FORMAT)
                .HasMaxLength(100);

            Property(e => e.UPDATEWITHNULL)
                .IsRequired()
                .HasMaxLength(1);

            Property(e => e.LASTMODDATETIME)
                .IsRequired();

            HasIndex(e => new { e.CIMPLAYOUTID, e.CIMPCOLUMNID })
                .IsUnique()
                .HasName("ems_cimp_layout_column_uk1");

            HasIndex(e => new { e.CIMPLAYOUTID, e.COLUMNORDER })
                .IsUnique()
                .HasName("ems_cimp_layout_column_uk2");

            HasRequired(e => e.EMS_CIMP_FILE_TYPE)
                .WithMany()
                .HasForeignKey(e => e.CIMPFILETYPEID)
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_CIMP_LAYOUT)
                .WithMany(e => e.EMS_CIMP_LAYOUT_COLUMNS)
                .HasForeignKey(e => new { e.CIMPLAYOUTID, e.CIMPFILETYPEID })
                .WillCascadeOnDelete();

            HasRequired(e => e.EMS_CIMP_COLUMN)
                .WithMany()
                .HasForeignKey(e => new { e.CIMPCOLUMNID, e.CIMPFILETYPEID })
                .WillCascadeOnDelete();
        }
    }
}
