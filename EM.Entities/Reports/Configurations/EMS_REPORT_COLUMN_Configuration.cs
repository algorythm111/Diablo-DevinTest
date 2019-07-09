using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_COLUMN_Configuration : EntityTypeConfiguration<EMS_REPORT_COLUMN>
    {
        public EMS_REPORT_COLUMN_Configuration()
        {
            
               Property(e => e.COLUMNID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.REPORTCODE)
                .IsUnicode(false);

            
                Property(e => e.SQLCOLUMNNAME)
                .IsUnicode(false);

            
                Property(e => e.COLUMNHEADING)
                .IsUnicode(false);

            
                Property(e => e.COLUMNALIGNMENTCODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COLUMNORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.SUBTOTALFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.COLUMNTYPECODE)
                .IsUnicode(false);

            
                Property(e => e.DISPLAYINHEADER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CONTROLBREAKLEVEL)
                .HasPrecision(38, 0);

            
                Property(e => e.PAGEBREAK)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.PAGEBREAK)
                .IsFixedLength()
                .IsUnicode(false);


                Property(e => e.SORTORDER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DONTPRINTREPEATINGVALUES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHOWONREPORT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LINKURL)
                .IsUnicode(false);

            
                Property(e => e.LINKURLPARAM)
                .IsUnicode(false);

            
                Property(e => e.LINKURLXMLPARAM)
                .IsUnicode(false);

            
                Property(e => e.AUTOADJUSTDECIMALPLACES)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CONTEXT)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.DONTPRINTREPEATINGVALUESKEY)
                .HasPrecision(38, 0);

                Property(e => e.USEFRACTIONALSHAREPRECISION)
                .IsFixedLength()
                .IsUnicode(false);


        }
    }
}
