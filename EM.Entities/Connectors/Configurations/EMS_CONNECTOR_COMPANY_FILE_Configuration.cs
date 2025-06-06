using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Connectors.Configurations
{
    public class EMS_CONNECTOR_COMPANY_FILE_Configuration : EntityTypeConfiguration<EMS_CONNECTOR_COMPANY_FILE>
    {
        public EMS_CONNECTOR_COMPANY_FILE_Configuration()
        {

            Property(e => e.CONNECTORCOMPANYFILEID)
                .HasPrecision(38, 0);


            Property(e => e.CONNECTORFILEID)
                .HasPrecision(38, 0);


            Property(e => e.FILENAME)
                .IsUnicode(false);


            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);


            Property(e => e.SCHEDULEID)
                .HasPrecision(38, 0);


            Property(e => e.APPROVEFLAG)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);


            Property(e => e.INCLUDED)
                .IsFixedLength()
                .IsUnicode(false);

            Property(e => e.TRANSFERPARMS)
                .IsUnicode(false);


            Property(e => e.IMPLEMENTATIONFILENAME)
                .IsUnicode(false);

            Property(e => e.LASTRUNDATETIME)
                .IsOptional();

            Property(e => e.ESPPFILE)
                .IsUnicode(false);

            HasMany(e => e.EMS_CONNECTOR_COMPANY_APPROVE)
                .WithRequired(e => e.EMS_CONNECTOR_COMPANY_FILE)
                .HasForeignKey(e => e.BROKERCOMPANYFILEID);

            HasMany(e => e.EMS_CIMP_LAYOUTS)
                .WithRequired(e => e.EMS_CONNECTOR_COMPANY_FILE);
        }
    }
}
