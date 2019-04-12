using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_SQL_Configuration : EntityTypeConfiguration<EMS_REPORT_SQL>
    {
        public EMS_REPORT_SQL_Configuration()
        {
            Property(e => e.REPORTCODE)
                .IsUnicode(false);

            Property(e => e.SEQUENCENBR)
                .HasPrecision(38, 0);

            Property(e => e.SQLSEGMENT)
                .IsUnicode(false);

            Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            Property(e => e.CONTEXT)
                .HasPrecision(38, 0);

            Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            Property(e => e.USERID)
                .HasPrecision(38, 0);

            Property(e => e.COMPANYID)
                .HasPrecision(38, 0);


        }
    }
}
