using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Equityholders.Configurations
{
    public class EMS_PARTICIPANT_DOCUMENT_Configuration : EntityTypeConfiguration<EMS_PARTICIPANT_DOCUMENT>
    {
        public EMS_PARTICIPANT_DOCUMENT_Configuration()
        {
            
                Property(e => e.DOCID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.CATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.DOCNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.DOCTITLE)
                .IsUnicode(false);

            
                Property(e => e.DESCR)
                .IsUnicode(false);

            
                Property(e => e.FILENAME)
                .IsUnicode(false);

            
                Property(e => e.CONTENTTYPE)
                .IsUnicode(false);

            
                Property(e => e.FILESIZE)
                .HasPrecision(38, 0);

            
                Property(e => e.PUBLICFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.DELETEDFLAG)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.MERGETYPEDOCUMENT)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TYPE)
                .IsUnicode(false);

            
                Property(e => e.ACCEPTANCEREQUIRED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.ISRESTRICTED)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.EXTSVC_EXTID)
                .IsUnicode(false);

            
                Property(e => e.EXTSVC_VENDOR_SERVICE_ID)
                .HasPrecision(38, 0);

            
                HasOptional(e => e.EMS_PARTICIPANT_DOCUMENT_FILE)
                .WithRequired(e => e.EMS_PARTICIPANT_DOCUMENT)
                .WillCascadeOnDelete();
        }
    }
}
