using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_FILE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_FILE>
    {
        public EMS_CONNECTOR_FILE_Configuration()
        {
            Property(e => e.CONNECTORFILEID)
                .HasPrecision(38, 0);

            Property(e => e.NAME)
                .IsUnicode(false);

            Property(e => e.DESCRIPTION)
                .IsUnicode(false);

            Property(e => e.DISPLAYNAME)
                .IsUnicode(false);

            Property(e => e.TRANSFERTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TEMPLATEFILENAME)
                .IsUnicode(false);

            Property(e => e.MAXRETRYCOUNT)
                .HasPrecision(38, 0);

            Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

            Property(e => e.OPTIONAL)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.IMPLEMENTATIONFILENAME)
                .IsUnicode(false);

            Property(e => e.TRANSFERPARMS)
                .IsUnicode(false);

            Property(e => e.ESPPFILE)
                .IsUnicode(false);

            HasMany(e => e.EMS_CONNECTOR_FILE_DEPENDENCY)
                .WithRequired(e => e.EMS_CONNECTOR_FILE)
                .HasForeignKey(e => e.PARENTFILEID);
           
            HasMany(e => e.EMS_CONNECTOR_FILE_DEPENDENCY1)
            .WithRequired(e => e.EMS_CONNECTOR_FILE1)
            .HasForeignKey(e => e.DEPENDENTFILEID);


            HasMany(e => e.EMS_BROKER_VALIDATION_KEYNAME)
                .WithOptional(e => e.EMS_CONNECTOR_FILE)
                .HasForeignKey(x => x.CONNECTORFILEID)
                .WillCascadeOnDelete(true);
        }
    }
}
