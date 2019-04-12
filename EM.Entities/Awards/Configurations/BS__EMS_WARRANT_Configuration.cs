using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class BS__EMS_WARRANT_Configuration : EntityTypeConfiguration<BS__EMS_WARRANT>
    {
        public BS__EMS_WARRANT_Configuration()
        {
            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.WARRANTNUMBER)
                .HasPrecision(38, 0);

            
                Property(e => e.WARRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.NUMBEROFSHARES)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYHOLDERCATEGORYID)
                .HasPrecision(38, 0);

            
                Property(e => e.SEARCHFIELD)
                .IsUnicode(false);

            
                Property(e => e.REGISTEREDNAME)
                .IsUnicode(false);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SHAREPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMMENTS)
                .IsUnicode(false);

            
                HasMany(e => e.BS__EMS_SECURITY_ISSUE)
                .WithOptional(e => e.BS__EMS_WARRANT)
                .WillCascadeOnDelete();
        }
    }
}
