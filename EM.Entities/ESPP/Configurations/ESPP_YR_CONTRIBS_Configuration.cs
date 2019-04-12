using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_YR_CONTRIBS_Configuration : EntityTypeConfiguration<ESPP_YR_CONTRIBS>
    {
        public ESPP_YR_CONTRIBS_Configuration()
        {
            
                Property(e => e.ESTANNUALCONTRIBSID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESPPPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ESTIMATEDCONTRIBUTIONS)
                .HasPrecision(38, 0);

            
                Property(e => e.CORRECTIONFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.MODIFICATION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);
        }
    }
}
