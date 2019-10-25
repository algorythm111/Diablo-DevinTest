using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_FIX_ORDER_Configuration : EntityTypeConfiguration<EMS_FIX_ORDER>
    {
        public EMS_FIX_ORDER_Configuration() 
        {
            
                Property(e => e.FIXORDERID)
                .HasPrecision(38, 0);
        
                Property(e => e.TRANSACTIONTYPEID)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.TRANSACTIONID)
                .IsUnicode(false);

                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.SESSIONID)
                .IsUnicode(false);

                Property(e => e.ACCOUNTNUMBER)
                .IsUnicode(false);

                Property(e => e.ACTION)
                .IsUnicode(false);

                Property(e => e.TICKERSYMBOL)
                .IsUnicode(false);

                Property(e => e.SHAREQUANTITY)
                .HasPrecision(38, 0);

                Property(e => e.FILLEDQUANTITY)
                .HasPrecision(38, 0);

                Property(e => e.PRICE)
                .HasPrecision(38, 0);

                Property(e => e.BROKERSTATUS)
                .IsUnicode(false);


                Property(e => e.STATUSMESSAGE)
                .IsUnicode(false);

                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

                Property(e => e.BROKERNAME)
                .IsUnicode(false);

                Property(e => e.ADVISORID)
                .HasPrecision(38, 0);

                Property(e => e.ADVISORNAME)
                .IsUnicode(false);

                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

                Property(e => e.LIMITPRICE)
                .HasPrecision(38, 0);

                Property(e => e.FIXMESSAGETYPE)
                .IsFixedLength()
                .IsUnicode(false);

                Property(e => e.ORDERTYPE)
                .HasPrecision(38, 0);

                Property(e => e.SIDE)
                .HasPrecision(38, 0);

                Property(e => e.TIMEINFORCE)
                .HasPrecision(38, 0);

                Property(e => e.BROKERORDERID)
                .IsUnicode(false);

                Property(e => e.ORIGINALFIXORDERID)
                .HasPrecision(38, 0);

                Property(e => e.BROKERTEXT)
                .IsUnicode(false);

                Property(e => e.CANCELLATIONREASONID)
                .HasPrecision(38, 0);

                Property(e => e.ORDERID)
                .HasPrecision(38, 0);

                Property(e => e.PARTIALFILLEDQUANTITY)
                .HasPrecision(38, 0);

                Property(e => e.PARTIALFILLFIRSTFIXORDERID)
                .HasPrecision(38, 0);

                HasMany(e => e.EMS_FIX_ORDER1)
                .WithOptional(e => e.EMS_FIX_ORDER2)
                .HasForeignKey(e => e.ORIGINALFIXORDERID);
        }

    }
}
