using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_TAX_ITEM_Configuration : EntityTypeConfiguration<EMS_TAX_ITEM>
    {
        public EMS_TAX_ITEM_Configuration()
        {
            
                Property(e => e.TAXITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.ITEMNAME)
                .IsUnicode(false);

            
                Property(e => e.ITEMCODE)
                .IsUnicode(false);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.COUNTRYLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.STATEORPROVINCELOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.DISTRICTORREGIONLOOKUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.CITY)
                .IsUnicode(false);

            
                Property(e => e.MINYTDCOMP)
                .HasPrecision(38, 0);

            
                Property(e => e.MAXYTDCOMP)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.APPLYTO)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ROUNDING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PRECISION)
                .HasPrecision(38, 0);

            
                Property(e => e.FICAMEDICAREFLAG)
                .IsFixedLength()
                .IsUnicode(false);


            Property(e => e.DEFAULTTAXITEMFLAG)
            .IsFixedLength()
            .IsUnicode(false);

                 Property(e => e.DEFAULTTAXITEMRESIDUALFLAG)
                .IsFixedLength()
                .IsUnicode(false);


            HasMany(e => e.EMS_TRANSACTION_TAX_LIST)
                .WithOptional(e => e.EMS_TAX_ITEM)
                .WillCascadeOnDelete();
        }
    }
}
