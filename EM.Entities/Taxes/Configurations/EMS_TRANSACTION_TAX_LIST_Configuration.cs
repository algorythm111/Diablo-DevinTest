using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Taxes.Configurations
{
    public class EMS_TRANSACTION_TAX_LIST_Configuration : EntityTypeConfiguration<EMS_TRANSACTION_TAX_LIST>
    {
        public EMS_TRANSACTION_TAX_LIST_Configuration()
        {
            
               Property(e => e.TRANSACTIONID)
               .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.SEQUENCENUM)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXITEMID)
                .HasPrecision(38, 0);

            
                Property(e => e.TAXITEMNAME)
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

            
                Property(e => e.RATEORAMOUNTCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.RATEORAMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.ANNUALSALARYLIMIT)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.ADDITIONALTAX)
                .HasPrecision(38, 0);

            
                Property(e => e.RATEUSED)
                .HasPrecision(38, 0);

            
                Property(e => e.ROUNDINGUSED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.PRECISIONUSED)
                .HasPrecision(38, 0);

                Property(e => e.TAXITEMCODE)
                    .IsUnicode(false);

                Property(e => e.TAXGROUPLOOKUPID)
                    .HasPrecision(38, 0);
        }
    }
}
