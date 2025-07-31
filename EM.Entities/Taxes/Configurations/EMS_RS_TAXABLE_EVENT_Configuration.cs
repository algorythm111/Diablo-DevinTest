using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_RS_TAXABLE_EVENT_Configuration : EntityTypeConfiguration<EMS_RS_TAXABLE_EVENT>
    {
        public EMS_RS_TAXABLE_EVENT_Configuration()
        {
            
                Property(e => e.RSTAXABLEEVENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSAWARDID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSUDEFERRALID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSTAXEVENTTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.SHARESTAXED)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.MARKETPRICEATTAXABLEEVENT)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWITHHELDFORTAXES)
                .HasPrecision(38, 0);
            
                Property(e => e.SHARESWITHHELDFORTAXESAPPLIED)
                .HasPrecision(38, 0);


                Property(e => e.SHAREELECTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TAXPAYMENTMETHOD)
                .IsUnicode(false);

            
                Property(e => e.TRADEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLECOMP)
                .HasPrecision(38, 0);

            
                Property(e => e.SHPAYRESCODE)
                .IsUnicode(false);

            
                Property(e => e.ADDITIONALTAX)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESWHFMV)
                .HasPrecision(38, 0);

            
                Property(e => e.SHARESSOLD)
                .HasPrecision(38, 0);

            
                Property(e => e.RSCLIENTRELEASEID)
                .IsUnicode(false);

            
                Property(e => e.RECALCWHTC)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DESHARESTAXED)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERFEES)
                .HasPrecision(38, 0);

            
                Property(e => e.RESIDUALCASHPAID)
                .HasPrecision(38, 0);

                Property(e => e.DIVEQUIVALENTSID)
                .HasPrecision(38, 0);

                HasOptional(e => e.BS__EMS_VESTING_SCHED_SEGMENT)
                .WithMany()
                .HasForeignKey(e => e.TRANCHEID);

            //HasMany(e => e.CDI_EXPORT_INDICATOR)
            //.WithOptional(e => e.EMS_RS_TAXABLE_EVENT)
            //.WillCascadeOnDelete();

            Property(e => e.PARENTEVENTID)
            .HasPrecision(38, 0);

            HasOptional(e => e.RE_WHTC_RELEASE_EVENT)
             .WithMany()
             .HasForeignKey(e => e.PARENTEVENTID)
             .WillCascadeOnDelete(true);
        }
    }
}
