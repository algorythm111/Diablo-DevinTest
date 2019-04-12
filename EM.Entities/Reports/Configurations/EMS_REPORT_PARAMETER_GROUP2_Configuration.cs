using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Reports.Configurations
{
    public class EMS_REPORT_PARAMETER_GROUP2_Configuration : EntityTypeConfiguration<EMS_REPORT_PARAMETER_GROUP2>
    {
        public EMS_REPORT_PARAMETER_GROUP2_Configuration()
        {
            
               Property(e => e.PARAMETERGROUPID)
               .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.ROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.CONTEXT)
                .IsUnicode(false);

            
                Property(e => e.USERID)
                .HasPrecision(38, 0);

            
                Property(e => e.GROUPID)
                .HasPrecision(38, 0);

            
                Property(e => e.LABELNAME)
                .IsUnicode(false);

            
                Property(e => e.TXTBOXREQUIRED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TXTBOXTYPE)
                .IsUnicode(false);

            
                Property(e => e.ITEMS)
                .IsUnicode(false);

            
                Property(e => e.KEYS)
                .IsUnicode(false);

            
                Property(e => e.SQL)
                .IsUnicode(false);

            
                Property(e => e.STOREDPROCEDURE)
                .IsUnicode(false);

            
                Property(e => e.CHKBOXDEFAULT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.CHKBOXVALUE)
                .IsUnicode(false);

            
                Property(e => e.DDBOXSELECTED)
                .IsUnicode(false);

            
                Property(e => e.DDBOXCASCADING)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DDBOXCHILDID)
                .IsUnicode(false);

            
                Property(e => e.DRFFROMLABEL)
                .IsUnicode(false);

            
                Property(e => e.DRFTOLABEL)
                .IsUnicode(false);

            
                Property(e => e.DRFFROMKEY)
                .IsUnicode(false);

            
                Property(e => e.DRFTOKEY)
                .IsUnicode(false);

            
                Property(e => e.DRFALLKEY)
                .IsUnicode(false);

            
                Property(e => e.SEARCHBOXDESCRIPTION)
                .IsUnicode(false);

            
                Property(e => e.FILTERSIZE)
                .IsUnicode(false);

            
                Property(e => e.DEFAULTFILTER)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DEFAULTVALUE)
                .IsUnicode(false);

            
                Property(e => e.SORTORDER)
                .HasPrecision(38, 0);

            
                Property(e => e.SEARCHBOXFIELD)
                .IsUnicode(false);

            
                Property(e => e.TXTBOXISRANGE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DDBOXPARENTID)
                .IsUnicode(false);

            
                Property(e => e.SELECTEDVALUESQL)
                .IsUnicode(false);

            
                Property(e => e.FILTERVISIBLESP)
                .IsUnicode(false);
        }
    }
}
