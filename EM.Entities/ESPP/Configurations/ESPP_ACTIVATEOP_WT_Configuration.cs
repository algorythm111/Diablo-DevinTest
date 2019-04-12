using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.ESPP.Configurations
{
    public class ESPP_ACTIVATEOP_WT_Configuration : EntityTypeConfiguration<ESPP_ACTIVATEOP_WT>
    {
        public ESPP_ACTIVATEOP_WT_Configuration()
        {

            
                Property(e => e.OFFERINGPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLLEDFROMOP)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLLEDTOOP)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.PURCHASEPERIODID)
                .HasPrecision(38, 0);

            
                Property(e => e.ENROLLMENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.EMPLOYEETRANSACTIONID)
                .HasPrecision(38, 0);

            
                Property(e => e.AMOUNT)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONTYPE)
                .IsUnicode(false);

            
                Property(e => e.INFO)
                .IsUnicode(false);

            
                Property(e => e.ELECTIONAMT)
                .HasPrecision(38, 0);

            
                Property(e => e.ELECTIONTYPE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACTIVATEOPID)
                .HasPrecision(38, 0);
        }
    }
}
