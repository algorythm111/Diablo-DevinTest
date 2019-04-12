using System;
using System.Collections.Generic;
using System.Data.Entity.ModelConfiguration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Exercises.Configurations
{
    public class EMS_ORDER_Configuration : EntityTypeConfiguration<EMS_ORDER>
    {
        public EMS_ORDER_Configuration()
        {
            
               Property(e => e.ORDERID)
               .HasPrecision(38, 0);

            
                Property(e => e.ORDERTYPEID)
                .HasPrecision(38, 0);

            
                Property(e => e.TRANSACTIONTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.FIXORDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERCISEID)
                .HasPrecision(38, 0);

            
                Property(e => e.RSTAXABLEEVENTID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYNAME)
                .IsUnicode(false);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERNAME)
                .IsUnicode(false);

            
                Property(e => e.BROKERID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERNAME)
                .IsUnicode(false);

            
                Property(e => e.ADVISORID)
                .HasPrecision(38, 0);

            
                Property(e => e.ADVISORNAME)
                .IsUnicode(false);

            
                Property(e => e.TICKERSYMBOL)
                .IsUnicode(false);

            
                Property(e => e.REQUESTEDSHAREQUANTITY)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTPRICEPAYMENTMETHOD)
                .IsUnicode(false);

            
                Property(e => e.TAXPAYMENTMETHOD)
                .IsUnicode(false);

            
                Property(e => e.SHAREELECTION)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FIRSTELECTEDSAVEUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.FIRSTELECTEDSAVEROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERORDERID)
                .IsUnicode(false);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ACCOUNTNUMBER)
                .IsUnicode(false);

            
                Property(e => e.ACTION)
                .IsUnicode(false);

            
                Property(e => e.FILLEDQUANTITY)
                .HasPrecision(38, 0);

            
                Property(e => e.FILLEDPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.BROKERSTATUS)
                .IsUnicode(false);

            
                Property(e => e.STATUSMESSAGE)
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.CANCELLATIONREASONID)
                .HasPrecision(38, 0);

            
                Property(e => e.ORDERCOMMENTS)
                .IsUnicode(false);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.REQUESTEDLIMITPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.FORM10B51FILEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.FORM144FILEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ORDSEQUENCENO)
                .HasPrecision(38, 0);

            
                Property(e => e.EXERERRORCODE)
                .IsUnicode(false);

            
                Property(e => e.CANCELREJECTED)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
