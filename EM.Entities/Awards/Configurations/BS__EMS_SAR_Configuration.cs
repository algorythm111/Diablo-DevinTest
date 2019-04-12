using System.Data.Entity.ModelConfiguration;

namespace EM.Entities.Awards.Configurations
{
    public class BS__EMS_SAR_Configuration : EntityTypeConfiguration<BS__EMS_SAR>
    {
        public BS__EMS_SAR_Configuration()
        {
            
                Property(e => e.SARID)
                .HasPrecision(38, 0);

            
                Property(e => e.SARTYPECODE)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.SHARESGRANTED)
                .HasPrecision(38, 0);

            
                Property(e => e.BASEPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.USETARGET)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.TARGETPRICE)
                .HasPrecision(38, 0);

            
                Property(e => e.STATUS)
                .IsFixedLength()
                .IsUnicode(false);

            
                Property(e => e.VESTINGSCHEDULEID)
                .HasPrecision(38, 0);

            
                Property(e => e.COMPANYID)
                .HasPrecision(38, 0);

            
                Property(e => e.VESTINGTEMPLATEID)
                .HasPrecision(38, 0);

            
                Property(e => e.GRANTID)
                .HasPrecision(38, 0);

            
                Property(e => e.SECURITYID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODROLEID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODCOMPANYFIRMID)
                .HasPrecision(38, 0);

            
                Property(e => e.LASTMODEMPSALESREPID)
                .HasPrecision(38, 0);

            
                Property(e => e.VARIABLEOPTIONSCHEDID)
                .HasPrecision(38, 0);

            
                Property(e => e.EQUITYHOLDERID)
                .HasPrecision(38, 0);

            
                Property(e => e.SARNUMBER)
                .IsUnicode(false);

            
                Property(e => e.STOCKOPTIONPLANID)
                .HasPrecision(38, 0);

            
                Property(e => e.FORFEITURERATE)
                .HasPrecision(7, 4);

            
                Property(e => e.LASTMODUSERID)
                .HasPrecision(38, 0);

            
                HasMany(e => e.BS__EMS_SAR_EXERCISE)
                .WithOptional(e => e.BS__EMS_SAR)
                .WillCascadeOnDelete();
        }
    }
}
