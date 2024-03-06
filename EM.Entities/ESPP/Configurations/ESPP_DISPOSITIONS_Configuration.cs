using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_DISPOSITIONS_Configuration : EntityTypeConfiguration<ESPP_DISPOSITIONS>
    {
        public ESPP_DISPOSITIONS_Configuration()
        {
            
                Property(e => e.DISPOSITIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DISPOSITIONTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.NRSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.SALEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLEGAIN)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXABLEINCOME)
                .HasPrecision(38, 0);

            
                Property(e => e.CLIENTDISPOSITIONID)
                .IsUnicode(false);

            
                Property(e => e.CLIENTEMPLOYEETRANSACTIONID)
                .IsUnicode(false);

            
                Property(e => e.SEQUENCENR)
                .HasPrecision(38, 0);

            
                Property(e => e.DISPOSITIONNUMBER)
                .IsUnicode(false);

            
                Property(e => e.SHIPPINGANDHANDLING)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERFEES)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONFEES)
                .HasPrecision(38, 0);

            
                Property(e => e.SECFEE)
                .HasPrecision(38, 0);

            
                Property(e => e.COMMISSION)
                .HasPrecision(38, 0);

            
                Property(e => e.FEESPAID)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.DISPOSITIONCURRENCY)
                        .HasMaxLength(3)
                        .IsFixedLength()
                        .IsUnicode(false);

                HasMany(e => e.ESPP_SALE_DISP_PURCH_LOT)
                    .WithOptional(e => e.ESPP_DISPOSITIONS)
                    .WillCascadeOnDelete();
        }
    }
}
